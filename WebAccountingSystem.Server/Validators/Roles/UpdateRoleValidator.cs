using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Roles
{
    public sealed class UpdateRoleValidator : AbstractValidator<UpdateRoleDto>
    {
        public UpdateRoleValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("معرّف الدور مطلوب.");

            Include(new CommandValidator());

            RuleFor(x => x.RoleName).NotEmpty().WithMessage("اسم الدور مطلوب.");
        }
    }
}
