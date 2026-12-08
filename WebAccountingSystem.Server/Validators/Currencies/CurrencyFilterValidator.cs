using FluentValidation;
using WebAccountingSystem.Server.DTOs.CurrencyDTOs;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Currencies
{
    public sealed class CurrencyFilterValidator : AbstractValidator<CurrencyFilterDto>
    {
        public CurrencyFilterValidator()
        {
            Include(new PagedFilterValidator());
        }
    }
}
