using Libra.Domain.Enums;

namespace Libra.Api.Authorization
{
    public static class RoleNames
    {
        public const string Member = nameof(UserRole.Member);
        public const string Librarian = nameof(UserRole.Librarian);
        public const string Admin = nameof(UserRole.Admin);

        public const string AdminOrLibrarian = Admin + "," + Librarian;
    }
}
