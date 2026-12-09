using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.GroupRoles
{
    public sealed class UpdateGroupRoleValidator : AbstractValidator<UpdateGroupRoleDto>
    {
        public UpdateGroupRoleValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("معرّف ارتباط المجموعة بالدور مطلوب.");

            Include(new CommandValidator<UpdateGroupRoleDto>(x => x.Notes));

            RuleFor(x => x.RoleGuid).NotEmpty().WithMessage("معرّف الدور مطلوب.");

            RuleFor(x => x.GroupGuid).NotEmpty().WithMessage("معرّف المجموعة مطلوب.");
        }
    }
}
