using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Roles
{
    public sealed class UpdateRoleValidator : AbstractValidator<UpdateRoleDto>
    {
        public UpdateRoleValidator()
        {
            Include(new CommandValidator<UpdateRoleDto>(x => x.Notes));

            RuleFor(x => x.RoleName).NotEmpty().WithMessage("اسم الدور مطلوب.");
        }
    }
}
