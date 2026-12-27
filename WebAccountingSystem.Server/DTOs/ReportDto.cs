namespace WebAccountingSystem.Server.DTOs
{
    public sealed record ReportTotalDto(string Currency, decimal Amount, int Count);
    public sealed record TopProductDto(string Name, string Barcode, long Quantity);
    public sealed record TopCategoryDto(string Name, long Quantity, int ProductCount);

    public sealed record BillReportDto(
        List<ReportTotalDto> Sales,
        List<ReportTotalDto> Purchases,
        List<TopProductDto> TopProducts,
        List<TopCategoryDto> TopCategories);

    public sealed record VoucherReportDto(
        List<ReportTotalDto> Receipts,
        List<ReportTotalDto> Payments,
        List<CashFlowDto> CashFlow);

    public sealed record CashFlowDto(string Currency, decimal Receipts, decimal Payments)
    {
        public decimal Net => Receipts - Payments;
    }

    public sealed record CurrencyUsageDto(Guid CurrencyId, string Currency, long BillCount, long VoucherCount)
    {
        public long Count => BillCount + VoucherCount;
    }
}
