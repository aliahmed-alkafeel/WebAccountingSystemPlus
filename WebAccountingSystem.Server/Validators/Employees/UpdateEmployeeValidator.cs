using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Employees
{
    public sealed class UpdateEmployeeValidator : AbstractValidator<UpdateEmployeeDto>
    {
        public UpdateEmployeeValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("معرّف الموظف مطلوب.");

            Include(new CommandValidator());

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
                .Matches(@"\A\+?[\p{Nd}() -]*\p{Nd}[\p{Nd}() -]*\z").WithMessage("تنسيق رقم الهاتف غير صحيح.");

            RuleFor(x => x.EmployeeStartingDate).NotEmpty().WithMessage("تاريخ بدء العمل مطلوب.");

            RuleFor(x => x.EmployeeEndingDate)
                .Must((employee, endDate) => endDate?.Date >= employee.EmployeeStartingDate.Date)
                .WithMessage("يجب أن يكون تاريخ انتهاء العمل في نفس يوم بدء العمل أو بعده.")
                .When(employee => employee.EmployeeEndingDate.HasValue);
        }
    }
}
