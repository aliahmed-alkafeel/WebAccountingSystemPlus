using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.GroupRoles
{
    public sealed class CreateGroupRoleValidator : AbstractValidator<CreateGroupRoleDto>
    {
        public CreateGroupRoleValidator()
        {
            Include(new CommandValidator<CreateGroupRoleDto>(x => x.Notes));

            RuleFor(x => x.RoleGuid).NotEmpty().WithMessage("معرّف الدور مطلوب.");

            RuleFor(x => x.GroupGuid).NotEmpty().WithMessage("معرّف المجموعة مطلوب.");
        }
    }
}
