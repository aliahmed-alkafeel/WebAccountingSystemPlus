using Microsoft.AspNetCore.Identity;

namespace WebAccountingSystem.Server.Validators.Employees
{
    public sealed class ArabicIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DefaultError() =>
            Describe(nameof(DefaultError), "تعذّر حفظ بيانات حساب الموظف.");

        public override IdentityError ConcurrencyFailure() =>
            Describe(nameof(ConcurrencyFailure), "تغيّرت بيانات الحساب أثناء الحفظ. أعد المحاولة.");

        public override IdentityError InvalidUserName(string? userName) =>
            Describe(nameof(InvalidUserName), "اسم المستخدم غير صالح.");

        public override IdentityError InvalidEmail(string? email) =>
            Describe(nameof(InvalidEmail), "البريد الإلكتروني غير صالح.");

        public override IdentityError DuplicateUserName(string userName) =>
            Describe(nameof(DuplicateUserName), "اسم المستخدم مستخدم من قبل موظف آخر.");

        public override IdentityError DuplicateEmail(string email) =>
            Describe(nameof(DuplicateEmail), "البريد الإلكتروني مستخدم من قبل موظف آخر.");

        public override IdentityError PasswordTooShort(int length) =>
            Describe(nameof(PasswordTooShort), $"يجب ألا تقل كلمة المرور عن {length} أحرف.");

        public override IdentityError PasswordRequiresDigit() =>
            Describe(nameof(PasswordRequiresDigit), "يجب أن تحتوي كلمة المرور على رقم واحد على الأقل من 0 إلى 9.");

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            Describe(nameof(PasswordRequiresUniqueChars), $"يجب أن تحتوي كلمة المرور على {uniqueChars} محارف مختلفة على الأقل.");

        private static IdentityError Describe(string code, string description) =>
            new() { Code = code, Description = description };
    }
}
