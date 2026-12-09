using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Employees
{
    public sealed class CreateEmployeeValidator : AbstractValidator<CreateEmployeeDto>
    {
        public CreateEmployeeValidator()
        {
            Include(new CommandValidator<CreateEmployeeDto>(x => x.Notes));

            RuleFor(x => x.GroupGuid).NotEmpty().WithMessage("معرّف المجموعة مطلوب.");

            RuleFor(x => x.FirstName).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("الاسم الأول مطلوب.")
                .MaximumLength(100).WithMessage("لا يمكن أن يتجاوز الاسم الأول 100 حرف.");

            RuleFor(x => x.LastName).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("الاسم الأخير مطلوب.")
                .MaximumLength(100).WithMessage("لا يمكن أن يتجاوز الاسم الأخير 100 حرف.");

            RuleFor(x => x.Email).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("البريد الإلكتروني مطلوب.")
                .MaximumLength(256).WithMessage("لا يمكن أن يتجاوز البريد الإلكتروني 256 حرفاً.")
                .EmailAddress().WithMessage("تنسيق البريد الإلكتروني غير صحيح.");

            RuleFor(x => x.UserName).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("اسم المستخدم مطلوب.")
                .MaximumLength(256).WithMessage("لا يمكن أن يتجاوز اسم المستخدم 256 حرفاً.")
                .Matches(@"\A[a-zA-Z0-9._@+\-]+\z").WithMessage("يُسمح في اسم المستخدم بالأحرف اللاتينية والأرقام والرموز . و _ و @ و + و - فقط.");

            RuleFor(x => x.PhoneNumber).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("رقم الهاتف مطلوب.")
                .MaximumLength(15).WithMessage("لا يمكن أن يتجاوز رقم الهاتف 15 حرف.")
                .Matches(@"\A\+?[0-9]{7,15}\z").WithMessage("تنسيق رقم الهاتف غير صحيح.");

            RuleFor(x => x.EmployeeStartingDate).NotEmpty().WithMessage("تاريخ بدء العمل مطلوب.");

            RuleFor(x => x.EmployeeEndingDate)
                .Must((employee, endDate) => endDate?.Date >= employee.EmployeeStartingDate.Date)
                .WithMessage("يجب أن يكون تاريخ انتهاء العمل في نفس يوم بدء العمل أو بعده.")
                .When(employee => employee.EmployeeEndingDate.HasValue);

            RuleFor(x => x.Password).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("كلمة المرور مطلوبة.")
                .MinimumLength(6).WithMessage("يجب ألا تقل كلمة المرور عن 6 أحرف.")
                .Matches("[0-9]").WithMessage("يجب أن تحتوي كلمة المرور على رقم واحد على الأقل من 0 إلى 9.");
        }
    }
}
