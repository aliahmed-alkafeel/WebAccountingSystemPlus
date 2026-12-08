using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Groups
{
    public sealed class UpdateGroupValidator : AbstractValidator<UpdateGroupDto>
    {
        public UpdateGroupValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("معرّف المجموعة مطلوب.");

            Include(new CommandValidator());

            RuleFor(x => x.GroupName).NotEmpty().WithMessage("اسم المجموعة مطلوب.");

            RuleFor(x => x.GroupRoles).NotNull().WithMessage("قائمة أدوار المجموعة مطلوبة.");

            RuleForEach(x => x.GroupRoles).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("بيانات أدوار المجموعة مطلوبة لكل عنصر.")
                .ChildRules(role => role.RuleFor(x => x.RoleGuid).NotEmpty()
                    .WithMessage("معرّف الدور مطلوب."));
        }
    }
}
