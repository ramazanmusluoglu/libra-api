using System.ComponentModel.DataAnnotations;

namespace Libra.Infrastructure.Authentication
{
    public sealed class PasswordResetTokenOptions
    {
        public const string SectionName = "PasswordReset";

        [Range(5, 1440)]
        public int LifetimeMinutes { get; init; } = 30;
    }
}
