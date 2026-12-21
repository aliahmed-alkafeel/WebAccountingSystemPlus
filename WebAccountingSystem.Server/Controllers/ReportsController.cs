using AccountingSystem.Entities;
using AccountingSystem.Services.Implementations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = UserRole.AccessBills + "," + UserRole.AccessVoucher)]
    public class ReportsController(ReportService reports) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken cancellationToken)
        {
            if (from == default || to < from || to > DateTime.MaxValue.AddMinutes(-1))
                return BadRequest(new { message = "يرجى تحديد فترة صحيحة للتقرير." });

            // يشمل التقرير كامل الدقيقة الأخيرة المحددة في النموذج.
            var until = to.AddMinutes(1);
            var bills = User.IsInRole(UserRole.AccessBills)
                ? await reports.GetBillsAsync(from, until, cancellationToken) : null;
            var vouchers = User.IsInRole(UserRole.AccessVoucher)
                ? await reports.GetVouchersAsync(from, until, cancellationToken) : null;

            return Ok(new { bills, vouchers });
        }
    }
}
