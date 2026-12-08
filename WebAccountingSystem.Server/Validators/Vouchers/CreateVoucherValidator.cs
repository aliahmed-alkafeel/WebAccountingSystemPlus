using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Vouchers
{
    public sealed class CreateVoucherValidator : AbstractValidator<CreateVoucherDto>
    {
        public CreateVoucherValidator()
        {
            Include(new CommandValidator());

            RuleFor(x => x.VoucherType).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("نوع السند مطلوب.")
                .Must(value => VoucherType.All.Contains(value)).WithMessage("نوع السند غير صالح.");

            RuleFor(x => x.CurrencyGuid).NotEmpty().WithMessage("معرّف العملة مطلوب.");

            RuleFor(x => x.AccountTreeGuid).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("معرّف الحساب مطلوب.")
                .NotEqual(Guid.Empty).WithMessage("معرّف الحساب غير صالح.");

            RuleFor(x => x.Amount).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("مبلغ السند مطلوب.")
                .GreaterThan(0).WithMessage("يجب أن يكون مبلغ السند أكبر من صفر.");
        }
    }
}
