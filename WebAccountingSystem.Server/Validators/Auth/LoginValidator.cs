using AccountingSystem.DTOs;
using FluentValidation;

namespace WebAccountingSystem.Server.Validators.Auth
{
    public sealed class LoginValidator : AbstractValidator<LoginDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.UserName).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("اسم المستخدم مطلوب.")
                .MaximumLength(256).WithMessage("لا يمكن أن يتجاوز اسم المستخدم 256 حرفاً.");

            RuleFor(x => x.Password).NotEmpty().WithMessage("كلمة المرور مطلوبة.");
        }
    }
}
