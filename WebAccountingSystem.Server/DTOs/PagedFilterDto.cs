using AccountingSystem.DTOs;
using System.ComponentModel.DataAnnotations;

namespace WebAccountingSystem.Server.DTOs
{
    public class PagedFilterDto : BaseQuery
    {

        public string? Search { get; set; }
        public string? Sort { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than 0.")]
        public int Page { get; set; } = 1;

        [Range(1, 1000, ErrorMessage = "Page size must be between 1 and 1000.")]
        public int PageSize { get; set; } = 10;
    }
}
