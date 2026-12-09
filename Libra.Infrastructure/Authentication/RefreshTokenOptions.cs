using System.ComponentModel.DataAnnotations;

namespace Libra.Infrastructure.Authentication
{
    public sealed class RefreshTokenOptions
    {
        public const string SectionName = "RefreshToken";

        [Range(1, 90)]
        public int LifetimeDays { get; init; } = 7;
    }
}
