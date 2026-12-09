using Libra.Domain.Enums;

namespace Libra.Domain.Entities
{
    public sealed class User : Entity<int>, IAuditable
    {
        private User()
        {
            // EF Core tarafından kullanılacak.
        }

        public User(
            string firstName,
            string lastName,
            string email,
            string passwordHash)
        {
            if (firstName is null)
                throw new ArgumentException("İsim boş olamaz.", nameof(firstName));

            if (lastName is null)
                throw new ArgumentException("Soyisim boş olamaz.", nameof(lastName));

            if (email is null)
                throw new ArgumentException("E-Posta adresi boş olamaz.", nameof(email));

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Email = email.Trim();
            NormalizedEmail = email.Trim().ToUpperInvariant();
            PasswordHash = passwordHash;

            Role = UserRole.Member;
            IsActive = true;
            IsEmailVerified = false;

        }

        //Bu metodu handler yerine entity’ye koydum. Çünkü “kullanıcının e-postasının doğrulanması” doğrudan kullanıcıya ait bir durum değişikliğidir.
        public void VerifyEmail(DateTimeOffset verifiedAtUtc)
        {
            if (IsEmailVerified)
                return;

            if (verifiedAtUtc > DateTimeOffset.UtcNow.AddMinutes(1))
            {
                throw new ArgumentOutOfRangeException(nameof(verifiedAtUtc), "Doğrulama tarihi gelecekte olamaz.");
            }

            IsEmailVerified = true;
            EmailVerifiedAtUtc = verifiedAtUtc;
        }

        public void ChangePassword(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentException("Parola hash değeri boş olamaz.", nameof(passwordHash));
            }

            PasswordHash = passwordHash;
        }


        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;
        public string NormalizedEmail { get; private set; } = string.Empty;

        public string PasswordHash { get; private set; } = string.Empty;

        public UserRole Role { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsEmailVerified { get; private set; }

        public DateTimeOffset CreatedAtUtc { get; private set; }
        public DateTimeOffset? UpdatedAtUtc { get; private set; }
        public DateTimeOffset? EmailVerifiedAtUtc { get; private set; }

    }
}
