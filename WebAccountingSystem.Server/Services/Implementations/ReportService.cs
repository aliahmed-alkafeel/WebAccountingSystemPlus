using AccountingSystem.Entities;
using AccountingSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using WebAccountingSystem.Server.DTOs;

namespace AccountingSystem.Services.Implementations
{
    public sealed class ReportService(IUnitOfWork unitOfWork)
    {
        public async Task<BillReportDto> GetBillsAsync(DateTime from, DateTime until, CancellationToken cancellationToken)
        {
            var lines = unitOfWork.Repository<BillItem>().NoTrackingSelect()
                .Where(line => !line.Bill.IsDeleted && line.Bill.Date >= from && line.Bill.Date < until);

            var totals = await lines
                .GroupBy(line => new { line.Bill.CurrencyGuid, line.Bill.Currency.CurrencyName, line.Bill.BillType })
                .OrderBy(group => group.Key.CurrencyName)
                .Select(group => new
                {
                    group.Key.BillType,
                    Total = new ReportTotalDto(group.Key.CurrencyName,
                        group.Sum(line => line.Price * line.Qty),
                        group.Select(line => line.BillGuid).Distinct().Count())
                })
                .ToListAsync(cancellationToken);

            var sales = lines.Where(line => line.Bill.BillType == BillType.Out);
            var topProducts = await sales
                .GroupBy(line => new { line.ItemGuid, line.Item.Name, line.Item.Barcode })
                .OrderByDescending(group => group.Sum(line => (long)line.Qty))
                .ThenBy(group => group.Key.Name)
                .ThenBy(group => group.Key.ItemGuid)
                .Take(5)
                .Select(group => new TopProductDto(group.Key.Name, group.Key.Barcode, group.Sum(line => (long)line.Qty)))
                .ToListAsync(cancellationToken);

            var topCategories = await sales
                .GroupBy(line => new { line.Item.CategoryGuid, line.Item.Category.Name })
                .OrderByDescending(group => group.Sum(line => (long)line.Qty))
                .ThenBy(group => group.Key.Name)
                .ThenBy(group => group.Key.CategoryGuid)
                .Take(5)
                .Select(group => new TopCategoryDto(group.Key.Name,
                    group.Sum(line => (long)line.Qty),
                    group.Select(line => line.ItemGuid).Distinct().Count()))
                .ToListAsync(cancellationToken);

            return new BillReportDto(
                totals.Where(row => row.BillType == BillType.Out).Select(row => row.Total).ToList(),
                totals.Where(row => row.BillType == BillType.In).Select(row => row.Total).ToList(),
                topProducts, topCategories);
        }

        public async Task<VoucherReportDto> GetVouchersAsync(DateTime from, DateTime until, CancellationToken cancellationToken)
        {
            var totals = await unitOfWork.Repository<Voucher>().NoTrackingSelect()
                .Where(v => v.Date >= from && v.Date < until)
                .GroupBy(v => new { v.CurrencyGuid, v.Currency.CurrencyName })
                .OrderBy(group => group.Key.CurrencyName)
                .Select(group => new
                {
                    Currency = group.Key.CurrencyName,
                    Receipts = group.Sum(v => v.VoucherType == VoucherType.Receipt ? (decimal)v.Amount : 0m),
                    Payments = group.Sum(v => v.VoucherType == VoucherType.Payment ? (decimal)v.Amount : 0m),
                    ReceiptCount = group.Count(v => v.VoucherType == VoucherType.Receipt),
                    PaymentCount = group.Count(v => v.VoucherType == VoucherType.Payment),
                    TopAccounts = group.Where(v => v.VoucherType == VoucherType.Payment)
                        .GroupBy(v => new { v.AccountTreeGuid, v.AccountTree.AccountCode, v.AccountTree.AccountName })
                        .OrderByDescending(account => account.Sum(v => (decimal)v.Amount))
                        .ThenBy(account => account.Key.AccountCode)
                        .ThenBy(account => account.Key.AccountTreeGuid)
                        .Take(5)
                        .Select(account => new PaymentAccountDto(account.Key.AccountCode,
                            account.Key.AccountName, account.Sum(v => (decimal)v.Amount)))
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            return new VoucherReportDto(
                totals.Where(t => t.ReceiptCount > 0).Select(t => new ReportTotalDto(t.Currency, t.Receipts, t.ReceiptCount)).ToList(),
                totals.Where(t => t.PaymentCount > 0).Select(t => new ReportTotalDto(t.Currency, t.Payments, t.PaymentCount)).ToList(),
                totals.Select(t => new CashFlowDto(t.Currency, t.Receipts, t.Payments, t.TopAccounts)).ToList());
        }
    }
}
