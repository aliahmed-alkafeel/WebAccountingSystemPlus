using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.AccountsTree
{
    public sealed class UpdateAccountsTreeValidator : AbstractValidator<UpdateAccountsTreeDto>
    {
        public UpdateAccountsTreeValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("معرّف الحساب مطلوب.");

            Include(new CommandValidator());

            RuleFor(x => x.AccountCode).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("رمز الحساب مطلوب.")
                .MaximumLength(50).WithMessage("لا يمكن أن يتجاوز رمز الحساب 50 حرفاً.");

            RuleFor(x => x.AccountName).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("اسم الحساب مطلوب.")
                .MaximumLength(200).WithMessage("لا يمكن أن يتجاوز اسم الحساب 200 حرفاً.");

            RuleFor(x => x.ParentGuid)
                .Cascade(CascadeMode.Stop)
                .NotEqual(Guid.Empty)
                .WithMessage("معرّف الحساب الأب غير صالح.")
                .Must((account, parentId) => parentId != account.Id)
                .WithMessage("لا يمكن أن يكون الحساب أباً لنفسه.");
        }
    }
}
