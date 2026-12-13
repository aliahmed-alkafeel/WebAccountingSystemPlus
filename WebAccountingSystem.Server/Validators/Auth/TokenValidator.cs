using FluentValidation;
using WebAccountingSystem.Server.DTOs;

namespace WebAccountingSystem.Server.Validators.Auth
{
    public sealed class TokenValidator : AbstractValidator<RequestTokenDto>
    {
        public TokenValidator()
        {
            RuleFor(x => x.AccessToken).NotEmpty().WithMessage("رمز الوصول مطلوب.");

            RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("رمز التجديد مطلوب.");
        }
    }
}
