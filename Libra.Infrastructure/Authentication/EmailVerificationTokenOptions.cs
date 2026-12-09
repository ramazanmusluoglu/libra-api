using System.ComponentModel.DataAnnotations;

namespace Libra.Infrastructure.Authentication
{
    public sealed class EmailVerificationTokenOptions
    {
        public const string SectionName = "EmailVerification";

        [Range(1, 168)]
        public int LifetimeHours { get; init; } = 24;
    }
}
