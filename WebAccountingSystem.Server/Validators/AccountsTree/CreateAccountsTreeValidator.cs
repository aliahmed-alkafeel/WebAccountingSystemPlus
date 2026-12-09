using AccountingSystem.DTOs;
using FluentValidation;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.AccountsTree
{
    public sealed class CreateAccountsTreeValidator : AbstractValidator<CreateAccountsTreeDto>
    {
        public CreateAccountsTreeValidator()
        {
            Include(new CommandValidator<CreateAccountsTreeDto>(x => x.Notes));

            RuleFor(x => x.AccountCode).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("رمز الحساب مطلوب.")
                .MaximumLength(50).WithMessage("لا يمكن أن يتجاوز رمز الحساب 50 حرفاً.");

            RuleFor(x => x.AccountName).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("اسم الحساب مطلوب.")
                .MaximumLength(200).WithMessage("لا يمكن أن يتجاوز اسم الحساب 200 حرفاً.");

            RuleFor(x => x.ParentGuid).NotEqual(Guid.Empty).WithMessage("معرّف الحساب الأب غير صالح.");
        }
    }
}
