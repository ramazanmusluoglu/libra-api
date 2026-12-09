using Libra.Application.Abstractions.Authentication;
using Libra.Application.Abstractions.Persistence;
using Libra.Infrastructure.Authentication;
using Libra.Infrastructure.Persistence;
using Libra.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Libra.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

            services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AppDbContext>());

            services.AddScoped<IBookMainCategoryRepository, BookMainCategoryRepository>();
            services.AddScoped<IBookSubCategoryRepository, BookSubCategoryRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            services.AddScoped<IPasswordHasher, AspNetCorePasswordHasher>();
            services.AddScoped<IAccessTokenProvider, JwtAccessTokenProvider>();
            services.AddScoped<IRefreshTokenProvider, SecureRefreshTokenProvider>();
            services.AddScoped<IRefreshSessionRepository, RefreshSessionRepository>();
            services.AddScoped<IEmailVerificationTokenProvider, SecureEmailVerificationTokenProvider>();
            services.AddScoped<IEmailVerificationTokenRepository, EmailVerificationTokenRepository>();
            services.AddScoped<IPasswordResetTokenProvider, SecurePasswordResetTokenProvider>();
            services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
            services.AddScoped<IAuthorRepository, AuthorRepository>();
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IBorrowBookRepository, BorrowBookRepository>();

            return services;
        }
    }
}
