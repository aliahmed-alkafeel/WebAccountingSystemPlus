using AccountingSystem.Entities;
using AccountingSystem.Exceptions.NotFound;
using AccountingSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using WebAccountingSystem.Server.Exceptions;

namespace WebAccountingSystem.Server.Extensions
{
    public static class AccountsTreeExtensions
    {
        public static async Task ValidateActiveLeafAsync(
            this IUnitOfWork unitOfWork,
            Guid accountGuid,
            CancellationToken cancellationToken)
        {
            var account = await unitOfWork.Repository<AccountsTree>()
                .NoTrackingSelect()
                .FirstOrDefaultAsync(
                    account => account.Id == accountGuid && !account.IsDeleted,
                    cancellationToken);

            if (account == null)
                throw new AccountsTreeNotFoundException(accountGuid);

            if (!account.IsActive || !account.IsLeaf)
                throw new ConflictException("يجب اختيار حساب فرعي فعّال.");
        }
    }
}