using FluentValidation;
using WebAccountingSystem.Server.DTOs.GroupDTOs;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Groups
{
    public sealed class GroupFilterValidator : AbstractValidator<GroupFilterDto>
    {
        public GroupFilterValidator()
        {
            Include(new PagedFilterValidator());

            RuleFor(x => x.RoleName).NotEmpty()
                .WithMessage("لا يمكن أن يكون اسم الصلاحية فارغاً عند استخدامه للتصفية.")
                .When(x => x.RoleName is not null);
        }
    }
}
