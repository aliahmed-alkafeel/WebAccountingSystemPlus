using AccountingSystem.DTOs;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebAccountingSystem.Server.Validators
{
    public static class RequestValidation
    {
        private const string ValidationTitle = "تعذّر التحقق من بيانات الطلب.";

        public static async Task<ValidationResult> ValidateUpdateAsync<T>(
            this IValidator<T> validator, T model, Guid routeId)
            where T : BaseCommand
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);

            if (model.Id != Guid.Empty && model.Id != routeId)
            {
                result.Errors.Add(new ValidationFailure(nameof(BaseCommand.Id),
                    "يجب أن يطابق المعرّف في بيانات الطلب المعرّف في مسار الطلب."));
            }

            return result;
        }

        public static ActionResult InvalidRequest(this ControllerBase controller, ValidationResult result)
        {
            foreach (var error in result.Errors)
            {
                controller.ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            return controller.ValidationProblem(title: ValidationTitle,
                modelStateDictionary: controller.ModelState);
        }

        public static IActionResult InvalidBindingResponse(ActionContext context)
        {
            var modelState = new ModelStateDictionary();
            foreach (var (field, entry) in context.ModelState)
            {
                if (entry.Errors.Count > 0)
                {
                    modelState.AddModelError(field, string.IsNullOrEmpty(field)
                        ? "بيانات الطلب مطلوبة أو تنسيقها غير صحيح."
                        : "قيمة الحقل مفقودة أو تنسيقها غير صحيح.");
                }
            }

            var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
            var details = factory.CreateValidationProblemDetails(context.HttpContext, modelState,
                title: ValidationTitle);

            return new BadRequestObjectResult(details)
            {
                ContentTypes = { "application/problem+json", "application/problem+xml" }
            };
        }
    }
}
