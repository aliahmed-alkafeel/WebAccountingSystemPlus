using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebAccountingSystem.Server.Validators
{
    public static class RequestValidation
    {
        private const string ValidationTitle = "بيانات الطلب غير صالحة.";

        public static ActionResult InvalidRequest(
            this ControllerBase controller, ValidationResult result, Guid? routeId = null)
        {
            foreach (var error in result.Errors)
            {
                controller.ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            if (routeId == Guid.Empty)
            {
                controller.ModelState.AddModelError("Id", "معرّف السجل في مسار الطلب مطلوب.");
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
