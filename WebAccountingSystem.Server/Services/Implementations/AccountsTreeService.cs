using AccountingSystem.Services.Interfaces;
using AccountingSystem.Repositories.Interfaces;
using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Exceptions.NotFound;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.AccountsTreeDTOs;
using WebAccountingSystem.Server.Exceptions;
using WebAccountingSystem.Server.Extensions;

namespace AccountingSystem.Services.Implementations
{
    public class AccountsTreesService : IAccountsTreeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggerManager _logger;

        public AccountsTreesService(IUnitOfWork unitOfWork, ILoggerManager logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResultDto<AccountsTreeDto, AccountsTreeFilterDto>> GetPagedAccountsAsync(AccountsTreeFilterDto filter)
        {
            var query = _unitOfWork.Repository<AccountsTree>().NoTrackingSelect();
            var search = filter.Search?.Trim() ?? string.Empty;
            var filtered = search.Length > 0 || filter.IsActive.HasValue || filter.IsLeaf.HasValue;

            if (filter.Tree && !filter.ParentGuid.HasValue && filtered)
            {
                var ids = await GetPathIdsAsync(filter.CancellationToken, search: search,
                    isActive: filter.IsActive, isLeaf: filter.IsLeaf);
                query = query.Where(account => ids.Contains(account.Id));
            }
            else
            {
                if (filter.Tree || filter.ParentGuid.HasValue)
                    query = query.Where(account => account.ParentGuid == filter.ParentGuid);
                if (search.Length > 0)
                    query = query.Where(account => account.AccountCode.Contains(search) || account.AccountName.Contains(search));
                if (filter.IsActive is bool isActive)
                    query = query.Where(account => account.IsActive == isActive);
                if (filter.IsLeaf is bool isLeaf)
                    query = query.Where(account => account.IsLeaf == isLeaf);
            }

            var ordered = filter.SortBy switch
            {
                "accountCode" => query.OrderByDirection(account => account.AccountCode, filter.SortOrder),
                "accountName" => query.OrderByDirection(account => account.AccountName, filter.SortOrder),
                "parent.accountName" => query.OrderByDirection(account => account.Parent == null ? null : account.Parent.AccountName, filter.SortOrder),
                "isLeaf" => query.OrderByDirection(account => account.IsLeaf, filter.SortOrder),
                "isActive" => query.OrderByDirection(account => account.IsActive, filter.SortOrder),
                "notes" => query.OrderByDirection(account => account.Notes, filter.SortOrder),
                _ => query.OrderByDirection(account => account.AccountCode,
                    filter.Tree || filter.ParentGuid.HasValue ? "asc" : "desc")
            };

            Expression<Func<AccountsTree, AccountsTreeDto>> project = account => new AccountsTreeDto
            {
                Id = account.Id,
                CreatedUserId = account.CreatedById ?? Guid.Empty,
                ParentGuid = account.ParentGuid,
                AccountCode = account.AccountCode,
                AccountName = account.AccountName,
                IsLeaf = account.IsLeaf,
                IsActive = account.IsActive,
                Notes = account.Notes,
                Parent = account.Parent == null ? null : new AccountsTreeDto
                {
                    Id = account.Parent.Id,
                    CreatedUserId = account.Parent.CreatedById ?? Guid.Empty,
                    AccountName = account.Parent.AccountName
                }
            };

            if (filter.PageSize != -1)
                return await ordered.ToPagedResultAsync(filter, project);

            var items = await ordered.Select(project).ToListAsync(filter.CancellationToken);
            return new PagedResultDto<AccountsTreeDto, AccountsTreeFilterDto>
            {
                Filter = filter,
                Items = items,
                CurrentPage = 1,
                PageSize = -1,
                TotalCount = items.Count,
                TotalPages = items.Count == 0 ? 0 : 1
            };
        }

        private async Task<List<Guid>> GetPathIdsAsync(
            CancellationToken cancellationToken,
            Guid? accountId = null, string search = "",
            bool? isActive = null, bool? isLeaf = null)
        {
            var accounts = _unitOfWork.Repository<AccountsTree>()
                .NoTrackingSelect()
                .Where(a => !a.IsDeleted);

            var current = await accounts
                .Where(a =>
                    (accountId == null || a.Id == accountId) &&
                    (search == "" || a.AccountCode.Contains(search) || a.AccountName.Contains(search)) &&
                    (isActive == null || a.IsActive == isActive) &&
                    (isLeaf == null || a.IsLeaf == isLeaf))
                .Select(a => a.Id)
                .ToListAsync(cancellationToken);

            var result = current.ToHashSet();

            while (current.Count > 0)
            {
                var parents = await accounts
                    .Where(a => current.Contains(a.Id)
                        && a.Parent != null
                        && !a.Parent.IsDeleted)
                    .Select(a => a.Parent!.Id)
                    .Distinct()
                    .ToListAsync(cancellationToken);

                current = parents.Where(id => result.Add(id)).ToList();
            }

            return result.ToList();
        }

        public async Task<List<AccountsTreeDto>> GetAllAccountsAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("AccountsTreesService: GetAllAccountsAsync started.");

            var accounts = await _unitOfWork.Repository<AccountsTree>()
                .NoTrackingSelect()
                .OrderByDescending(a => a.AccountCode)
                .ToListAsync(cancellationToken);

            var accountDtos = accounts
                .Select(a => new AccountsTreeDto
                {
                    Id = a.Id,
                    CreatedUserId = a.CreatedById ?? Guid.Empty,
                    ParentGuid = a.ParentGuid,
                    AccountCode = a.AccountCode,
                    AccountName = a.AccountName,
                    IsLeaf = a.IsLeaf,
                    IsActive = a.IsActive,
                    Notes = a.Notes
                })
                .ToList();

            _logger.LogInfo($"AccountsTreesService: Retrieved {accountDtos.Count} accounts successfully.");
            return accountDtos;
        }

        public async Task<AccountsTreeDto> GetAccountByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"AccountsTreesService: GetAccountByIdAsync started for account ID {id}.");

            var entity = await _unitOfWork.Repository<AccountsTree>()
                .NoTrackingSelect()
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

            if (entity == null)
            {
                _logger.LogWarn($"AccountsTreesService: Account with ID {id} was not found.");
                throw new AccountsTreeNotFoundException(id);
            }

            _logger.LogInfo($"AccountsTreesService: Account with ID {id} retrieved successfully.");
            return new AccountsTreeDto
            {
                Id = entity.Id,
                CreatedUserId = entity.CreatedById ?? Guid.Empty,
                ParentGuid = entity.ParentGuid,
                AccountCode = entity.AccountCode,
                AccountName = entity.AccountName,
                IsLeaf = entity.IsLeaf,
                IsActive = entity.IsActive,
                Notes = entity.Notes
            };
        }

        public async Task<AccountsTreeDto> CreateAccountAsync(CreateAccountsTreeDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("AccountsTreesService: CreateAccountAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات الحساب مطلوبة.");
            }

            _logger.LogDebug(
                $"AccountsTreesService: CreateAccountAsync started for account '{model.AccountCode}' " +
                $"under parent ID {model.ParentGuid}.");

            // التحقق من الحساب الأب قبل إضافة الحساب الجديد.
            if (model.ParentGuid.HasValue)
            {
                var parent = await _unitOfWork.Repository<AccountsTree>()
                    .Select()
                    .FirstOrDefaultAsync(a => a.Id == model.ParentGuid.Value, model.CancellationToken);

                if (parent == null)
                {
                    _logger.LogWarn($"AccountsTreesService: Parent account with ID {model.ParentGuid.Value} was not found.");
                    throw new AccountsTreeNotFoundException(model.ParentGuid.Value);
                }

                await EnsureCanBecomeParentAsync(parent, model.IsActive, model.CancellationToken);
                parent.IsLeaf = false;
                _unitOfWork.Repository<AccountsTree>().Update(parent);
            }

            var account = new AccountsTree
            {
                ParentGuid = model.ParentGuid,
                AccountCode = model.AccountCode,
                AccountName = model.AccountName,

                // لا يمكن تفعيل حساب إذا كان حسابه الأب غير فعال.
                IsActive = model.IsActive,

                Notes = model.Notes,
                IsLeaf = true
            };

            await _unitOfWork.Repository<AccountsTree>().AddAsync(account, model.CancellationToken);

            var created = await _unitOfWork.SaveChangesAsync(model.CancellationToken) > 0;

            if (created)
            {
                _logger.LogInfo($"AccountsTreesService: Account with ID {account.Id} and code '{account.AccountCode}' created successfully.");
            }
            else
            {
                _logger.LogWarn($"AccountsTreesService: Account with code '{model.AccountCode}' was not created because no changes were saved.");
            }

            return await GetAccountByIdAsync(account.Id, model.CancellationToken);
        }

        public async Task<AccountsTreeDto> UpdateAccountAsync(Guid id, UpdateAccountsTreeDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("AccountsTreesService: UpdateAccountAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات الحساب مطلوبة.");
            }

            _logger.LogDebug($"AccountsTreesService: UpdateAccountAsync started for account ID {id}.");

            var account = await _unitOfWork.Repository<AccountsTree>()
                .Select()
                .FirstOrDefaultAsync(a => a.Id == id, model.CancellationToken);

            if (account == null)
            {
                _logger.LogWarn($"AccountsTreesService: Account with ID {id} was not found for update.");
                throw new AccountsTreeNotFoundException(id);
            }

            var oldParentGuid = account.ParentGuid;
            var newParentGuid = model.ParentGuid;

            _logger.LogDebug(
                $"AccountsTreesService: Updating account ID {account.Id} parent from {oldParentGuid} to {newParentGuid}.");

            AccountsTree newParent = null;

            if (newParentGuid.HasValue)
            {
                // منع تكوين دورة في شجرة الحسابات.
                await EnsureNoCycleAsync(account.Id, newParentGuid.Value, model.CancellationToken);

                newParent = await _unitOfWork.Repository<AccountsTree>()
                    .Select()
                    .FirstOrDefaultAsync(a => a.Id == newParentGuid.Value, model.CancellationToken);

                if (newParent == null)
                {
                    _logger.LogWarn($"AccountsTreesService: New parent account with ID {newParentGuid.Value} was not found.");
                    throw new AccountsTreeNotFoundException(newParentGuid.Value);
                }
            }
            if (newParent != null)
            {
                await EnsureCanBecomeParentAsync(newParent, model.IsActive, model.CancellationToken);
            }

            if (oldParentGuid != newParentGuid)
            {
                // تحديث حالة الأب القديم.
                if (oldParentGuid.HasValue)
                {
                    await RefreshParentLeafAsync(
                        oldParentGuid.Value,
                        excludedChildId: account.Id,
                        cancellationToken: model.CancellationToken);
                }

                if (newParent != null)
                {
                    newParent.IsLeaf = false;
                    _unitOfWork.Repository<AccountsTree>().Update(newParent);
                }
            }

            account.ParentGuid = newParentGuid;
            account.AccountCode = model.AccountCode;
            account.AccountName = model.AccountName;
            account.Notes = model.Notes;

            account.IsActive = model.IsActive;

            _unitOfWork.Repository<AccountsTree>().Update(account);

            if (!account.IsActive)
                await DeactivateDescendantAccountsAsync(account.Id, model.CancellationToken);

            await _unitOfWork.SaveChangesAsync(model.CancellationToken);

            _logger.LogInfo($"AccountsTreesService: Account with ID {account.Id} updated successfully.");
            return await GetAccountByIdAsync(account.Id, model.CancellationToken);
        }

        private async Task DeactivateDescendantAccountsAsync(Guid accountId, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"AccountsTreesService: Deactivating descendant accounts of account ID {accountId}.");

            var accounts = await _unitOfWork.Repository<AccountsTree>()
                .Select()
                .ToListAsync(cancellationToken);

            var childrenLookup = accounts.ToLookup(a => a.ParentGuid);

            var stack = new Stack<Guid>();
            var visited = new HashSet<Guid>();

            stack.Push(accountId);

            while (stack.Count > 0)
            {
                var parentId = stack.Pop();

                foreach (var child in childrenLookup[parentId])
                {
                    if (!visited.Add(child.Id))
                        continue;

                    if (child.IsActive)
                    {
                        child.IsActive = false;
                        _unitOfWork.Repository<AccountsTree>().Update(child);
                        _logger.LogDebug($"AccountsTreesService: Deactivated descendant account with ID {child.Id}.");
                    }

                    stack.Push(child.Id);
                }
            }
        }

        public async Task<AccountsTreeDto> DeleteAccountAsync(Guid modelId, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"AccountsTreesService: DeleteAccountAsync started for account ID {modelId}.");

            var result = await _unitOfWork.Repository<AccountsTree>()
                .Select()
                .Where(a => a.Id == modelId)
                .Select(a => new
                {
                    Account = a,
                    HasTransactions = a.Bills.Any(b => !b.IsDeleted) || a.Vouchers.Any(v => !v.IsDeleted)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (result == null)
            {
                _logger.LogWarn($"AccountsTreesService: Account with ID {modelId} was not found for deletion.");
                throw new AccountsTreeNotFoundException(modelId);
            }

            if (result.HasTransactions)
                throw new ConflictException("لا يمكن حذف الحساب لارتباطه بحركة مالية (فاتورة أو سند).");

            var account = result.Account;
            var hasChildren = await _unitOfWork.Repository<AccountsTree>()
                .NoTrackingSelect()
                .AnyAsync(a => a.ParentGuid == modelId, cancellationToken);

            if (hasChildren)
            {
                _logger.LogWarn($"AccountsTreesService: Account with ID {modelId} cannot be deleted because it has child accounts.");
                throw new InvalidOperationException(
                    "لا يمكن حذف حساب لديه حسابات فرعية.");
            }

            if (account.ParentGuid.HasValue)
            {
                await RefreshParentLeafAsync(
                    account.ParentGuid.Value,
                    excludedChildId: modelId,
                    cancellationToken: cancellationToken);
            }

            var deletedAccount = await GetAccountByIdAsync(modelId, cancellationToken);

            _unitOfWork.Repository<AccountsTree>().Delete(account);

            var deleted = await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;

            if (deleted)
            {
                _logger.LogInfo($"AccountsTreesService: Account with ID {modelId} deleted successfully.");
            }
            else
            {
                _logger.LogWarn($"AccountsTreesService: Account with ID {modelId} was not deleted because no changes were saved.");
            }

            return deletedAccount;
        }
        public Task<List<AccountsTreeDto>> GetValidParentAccountsAsync(
            bool isChildActive,
            CancellationToken cancellationToken = default)
        {
            return GetValidParentAccountsQuery(isChildActive)
                .OrderBy(a => a.AccountCode)
                .Select(a => new AccountsTreeDto
                {
                    Id = a.Id,
                    CreatedUserId = a.CreatedById ?? Guid.Empty,
                    ParentGuid = a.ParentGuid,
                    AccountCode = a.AccountCode,
                    AccountName = a.AccountName,
                    IsLeaf = a.IsLeaf,
                    IsActive = a.IsActive,
                    Notes = a.Notes
                })
                .ToListAsync(cancellationToken);
        }
        private async Task RefreshParentLeafAsync(
            Guid parentId,
            Guid excludedChildId,
            CancellationToken cancellationToken = default)
        {
            var parent = await _unitOfWork.Repository<AccountsTree>()
                .Select()
                .FirstOrDefaultAsync(a => a.Id == parentId, cancellationToken);

            if (parent == null)
            {
                _logger.LogDebug($"AccountsTreesService: Parent account with ID {parentId} was not found while refreshing leaf status.");
                return;
            }

            parent.IsLeaf = !await _unitOfWork.Repository<AccountsTree>()
                .NoTrackingSelect()
                .AnyAsync(a => a.ParentGuid == parentId &&
                               a.Id != excludedChildId,
                    cancellationToken);

            _unitOfWork.Repository<AccountsTree>().Update(parent);

            _logger.LogDebug($"AccountsTreesService: Refreshed leaf status for parent account ID {parentId} to {parent.IsLeaf}.");
        }

        private async Task EnsureCanBecomeParentAsync(
            AccountsTree parent,
            bool isChildActive,
            CancellationToken cancellationToken = default)
        {
            var isValid = await GetValidParentAccountsQuery(isChildActive)
                .AnyAsync(a => a.Id == parent.Id, cancellationToken);

            if (isValid)
                return;

            if (parent.IsDeleted)
                throw new AccountsTreeNotFoundException(parent.Id);

            if (isChildActive && !parent.IsActive)
                throw new ConflictException("يجب اختيار حساب أب فعّال للحسابات الفعالة.");

            _logger.LogWarn($"AccountsTreesService: Account with ID {parent.Id} cannot become a parent because it is linked to bills or vouchers.");

            throw new InvalidOperationException(
                "لا يمكن تحويل هذا الحساب إلى حساب أب لارتباطه بفواتير أو سندات مالية.");
        }
        private IQueryable<AccountsTree> GetValidParentAccountsQuery(bool isChildActive)
        {
            return _unitOfWork.Repository<AccountsTree>()
                .NoTrackingSelect()
                .Where(a => !a.IsDeleted
                    && (!isChildActive || a.IsActive)
                    && !a.Bills.Any(b => !b.IsDeleted)
                    && !a.Vouchers.Any(v => !v.IsDeleted));
        }
        private async Task EnsureNoCycleAsync(
            Guid accountId,
            Guid newParentId,
            CancellationToken cancellationToken = default)
        {
            var path = await GetPathIdsAsync(cancellationToken, newParentId);
            if (path.Contains(accountId))
            {
                _logger.LogWarn($"AccountsTreesService: Account with ID {accountId} cannot be moved under itself or one of its descendants.");
                throw new InvalidOperationException(
                    "لا يمكن نقل الحساب تحت نفسه أو تحت أحد حساباته الفرعية.");
            }
        }
    }
}
