using FluentValidation;
using WebAccountingSystem.Server.DTOs.EmployeeDTOs;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Employees
{
    public sealed class EmployeeFilterValidator : AbstractValidator<EmployeeFilterDto>
    {
        public EmployeeFilterValidator()
        {
            Include(new PagedFilterValidator());
          
            RuleFor(x => x.GroupName).NotEmpty()
                .WithMessage("لا يمكن أن يكون اسم المجموعة فارغاً عند استخدامه للتصفية.")
                .When(x => x.GroupName is not null);
        }
    }
}
