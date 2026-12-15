using FluentValidation;
using WebAccountingSystem.Server.DTOs.AccountsTreeDTOs;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.AccountsTree
{
    public sealed class AccountsTreeFilterValidator : AbstractValidator<AccountsTreeFilterDto>
    {
        public AccountsTreeFilterValidator()
        {
            Include(new PagedFilterValidator(allowUnpaged: true));
            RuleFor(x => x.Page).Equal(1).WithMessage("يجب أن يكون رقم الصفحة 1 عند إلغاء الترقيم.")
                .When(x => x.PageSize == -1);
            RuleFor(x => x.ParentGuid).NotEqual(Guid.Empty).WithMessage("معرّف الحساب الأب غير صالح.");
        }
    }
}
