using FluentValidation;
using WebAccountingSystem.Server.DTOs.AccountsTreeDTOs;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.AccountsTree
{
    public sealed class AccountsTreeFilterValidator : AbstractValidator<AccountsTreeFilterDto>
    {
        public AccountsTreeFilterValidator()
        {
            Include(new PagedFilterValidator());
        }
    }
}
