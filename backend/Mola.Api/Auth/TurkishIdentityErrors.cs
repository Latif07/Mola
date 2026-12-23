using Microsoft.AspNetCore.Identity;

namespace Mola.Api.Auth;

// Registration errors reach parents as-is, so they are worded in Turkish. Rules are unchanged.
public class TurkishIdentityErrors : IdentityErrorDescriber
{
    private static IdentityError Error(string code, string text) => new() { Code = code, Description = text };

    public override IdentityError DefaultError() =>
        Error(nameof(DefaultError), "Bir sorun oluştu. Lütfen tekrar deneyin.");
    public override IdentityError DuplicateEmail(string email) =>
        Error(nameof(DuplicateEmail), "Bu e-posta adresiyle zaten bir hesap var.");
    public override IdentityError DuplicateUserName(string userName) =>
        Error(nameof(DuplicateUserName), "Bu e-posta adresiyle zaten bir hesap var.");
    public override IdentityError InvalidEmail(string? email) =>
        Error(nameof(InvalidEmail), "Geçerli bir e-posta adresi yazın.");
    public override IdentityError InvalidUserName(string? userName) =>
        Error(nameof(InvalidUserName), "Geçerli bir e-posta adresi yazın.");
    public override IdentityError PasswordTooShort(int length) =>
        Error(nameof(PasswordTooShort), $"Parola en az {length} karakter olmalı.");
    public override IdentityError PasswordRequiresDigit() =>
        Error(nameof(PasswordRequiresDigit), "Parolada en az bir rakam olmalı.");
    public override IdentityError PasswordRequiresLower() =>
        Error(nameof(PasswordRequiresLower), "Parolada en az bir küçük harf (a-z) olmalı.");
    public override IdentityError PasswordRequiresUpper() =>
        Error(nameof(PasswordRequiresUpper), "Parolada en az bir büyük harf (A-Z) olmalı.");
    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Error(nameof(PasswordRequiresNonAlphanumeric), "Parolada en az bir işaret olmalı (ör. ! ? . -).");
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
        Error(nameof(PasswordRequiresUniqueChars), $"Parolada en az {uniqueChars} farklı karakter olmalı.");
}
