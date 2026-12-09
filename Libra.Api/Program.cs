using FluentValidation;
using Libra.Api.Middleware;
using Libra.Api.OpenApi;
using Libra.Api.RateLimiting;
using Libra.Application.Abstractions.Notifications;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Features.Authentication;
using Libra.Application.Features.Authors.Create;
using Libra.Application.Features.Authors.Delete;
using Libra.Application.Features.Authors.GetAll;
using Libra.Application.Features.Authors.GetById;
using Libra.Application.Features.Authors.Update;
using Libra.Application.Features.BookMainCategories.Create;
using Libra.Application.Features.BookMainCategories.Delete;
using Libra.Application.Features.BookMainCategories.GetAll;
using Libra.Application.Features.BookMainCategories.GetById;
using Libra.Application.Features.BookMainCategories.Update;
using Libra.Application.Features.Books.Create;
using Libra.Application.Features.Books.Delete;
using Libra.Application.Features.Books.GetAll;
using Libra.Application.Features.Books.GetById;
using Libra.Application.Features.Books.Update;
using Libra.Application.Features.BookSubCategories.Create;
using Libra.Application.Features.BookSubCategories.Delete;
using Libra.Application.Features.BookSubCategories.GetAll;
using Libra.Application.Features.BookSubCategories.GetById;
using Libra.Application.Features.BookSubCategories.Update;
using Libra.Application.Features.BorrowBooks.CreateLoan;
using Libra.Application.Features.BorrowBooks.ReturnBook;
using Libra.Application.Features.Users;
using Libra.Infrastructure;
using Libra.Infrastructure.Authentication;
using Libra.Infrastructure.Integrations;
using Libra.Infrastructure.Integrations.Email;
using Libra.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new()
        {
            Title = "Libra API",
            Version = "v1",
            Description = "Libra kütüphane uygulamasının REST API dokümantasyonu."
        };

        return Task.CompletedTask;
    });

    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    options.AddOperationTransformer<AuthOperationTransformer>();
    options.AddOperationTransformer<StandardResponsesOperationTransformer>();
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("DefaultConnection connection string bulunamadı.");

builder.Services.AddInfrastructure(connectionString);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddScoped<IValidator<CreateBookMainCategoryCommand>, CreateBookMainCategoryValidator>();
builder.Services.AddScoped<CreateBookMainCategoryHandler>();

builder.Services.AddScoped<IValidator<GetBookMainCategoryByIdQuery>, GetBookMainCategoryByIdValidator>();
builder.Services.AddScoped<GetBookMainCategoryByIdHandler>();

builder.Services.AddScoped<GetBookMainCategoriesHandler>();

builder.Services.AddScoped<IValidator<UpdateBookMainCategoryCommand>, UpdateBookMainCategoryValidator>();
builder.Services.AddScoped<UpdateBookMainCategoryHandler>();

builder.Services.AddScoped<IValidator<DeleteBookMainCategoryCommand>, DeleteBookMainCategoryValidator>();
builder.Services.AddScoped<DeleteBookMainCategoryHandler>();


builder.Services.AddScoped<IValidator<CreateBookSubCategoryCommand>, CreateBookSubCategoryValidator>();
builder.Services.AddScoped<CreateBookSubCategoryHandler>();

builder.Services.AddScoped<IValidator<GetBookSubCategoryByIdQuery>, GetBookSubCategoryByIdValidator>();
builder.Services.AddScoped<GetBookSubCategoryByIdHandler>();

builder.Services.AddScoped<GetBookSubCategoriesHandler>();

builder.Services.AddScoped<IValidator<UpdateBookSubCategoryCommand>, UpdateBookSubCategoryValidator>();
builder.Services.AddScoped<UpdateBookSubCategoryHandler>();

builder.Services.AddScoped<IValidator<DeleteBookSubCategoryCommand>, DeleteBookSubCategoryValidator>();
builder.Services.AddScoped<DeleteBookSubCategoryHandler>();

builder.Services.AddScoped<IValidator<RegisterCommand>, RegisterValidator>();
builder.Services.AddScoped<RegisterHandler>();

builder.Services.AddScoped<IValidator<LoginCommand>, LoginValidator>();
builder.Services.AddScoped<LoginHandler>();

builder.Services.AddScoped<IValidator<RefreshCommand>, RefreshValidator>();
builder.Services.AddScoped<RefreshHandler>();

builder.Services.AddScoped<IValidator<LogoutCommand>, LogoutValidator>();

builder.Services.AddScoped<LogoutHandler>();

builder.Services.AddScoped<IValidator<GetBookMainCategoriesQuery>, GetBookMainCategoriesValidator>();

builder.Services.AddScoped<IValidator<GetBookSubCategoriesQuery>, GetBookSubCategoriesValidator>();

builder.Services.AddScoped<IValidator<VerifyEmailCommand>, VerifyEmailValidator>();
builder.Services.AddScoped<VerifyEmailHandler>();

builder.Services.AddScoped<IValidator<ResendEmailVerificationCommand>, ResendEmailVerificationValidator>();
builder.Services.AddScoped<ResendEmailVerificationHandler>();

builder.Services.AddScoped<IValidator<ForgotPasswordCommand>, ForgotPasswordValidator>();
builder.Services.AddScoped<ForgotPasswordHandler>();

builder.Services.AddScoped<IValidator<ResetPasswordCommand>, ResetPasswordValidator>();
builder.Services.AddScoped<ResetPasswordHandler>();

builder.Services.AddScoped<IValidator<CreateAuthorCommand>, CreateAuthorValidator>();
builder.Services.AddScoped<CreateAuthorHandler>();

builder.Services.AddScoped<IValidator<GetByIdAuthorQuery>, GetByIdAuthorValidator>();
builder.Services.AddScoped<GetByIdAuthorHandler>();

builder.Services.AddScoped<IValidator<GetAuthorsQuery>, GetAuthorsValidator>();
builder.Services.AddScoped<GetAuthorsHandler>();

builder.Services.AddScoped<IValidator<UpdateAuthorCommand>, UpdateAuthorValidator>();
builder.Services.AddScoped<UpdateAuthorHandler>();

builder.Services.AddScoped<IValidator<DeleteAuthorCommand>, DeleteAuthorValidator>();
builder.Services.AddScoped<DeleteAuthorHandler>();


builder.Services.AddScoped<IValidator<CreateBookCommand>, CreateBookValidator>();
builder.Services.AddScoped<CreateBookHandler>();

builder.Services.AddScoped<IValidator<GetBookByIdQuery>, GetBookByIdValidator>();
builder.Services.AddScoped<GetBookByIdHandler>();

builder.Services.AddScoped<IValidator<GetBooksQuery>, GetBooksValidator>();
builder.Services.AddScoped<GetBooksHandler>();

builder.Services.AddScoped<IValidator<UpdateBookCommand>, UpdateBookValidator>();
builder.Services.AddScoped<UpdateBookHandler>();

builder.Services.AddScoped<IValidator<DeleteBookCommand>, DeleteBookValidator>();
builder.Services.AddScoped<DeleteBookHandler>();


builder.Services.AddScoped<IValidator<GetUserByIdQuery>, GetUserByIdValidator>();
builder.Services.AddScoped<GetUserByIdHandler>();


builder.Services.AddScoped<IValidator<CreateLoanCommand>, CreateLoanValidator>();
builder.Services.AddScoped<CreateLoanHandler>();

builder.Services.AddScoped<IValidator<ReturnBookCommand>, ReturnBookValidator>();
builder.Services.AddScoped<ReturnBookHandler>();

builder.Services.AddScoped<IValidator<PayPenaltyCommand>, PayPenaltyValidator>();
builder.Services.AddScoped<PayPenaltyHandler>();


var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionName);

builder.Services.AddOptions<JwtOptions>().Bind(jwtSection).ValidateDataAnnotations().ValidateOnStart();

var jwtOptions = jwtSection.Get<JwtOptions>() ?? throw new InvalidOperationException("JWT ayarları bulunamadı.");

byte[] signingKeyBytes;

try
{
    signingKeyBytes = Convert.FromBase64String(jwtOptions.SigningKey);
}
catch (FormatException)
{
    throw new InvalidOperationException("JWT signing key geçerli bir Base64 değeri değil.");
}

if (signingKeyBytes.Length < 32)
{
    throw new InvalidOperationException("JWT signing key en az 256 bit olmalıdır.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(signingKeyBytes),

            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,

            ValidateLifetime = true,
            RequireExpirationTime = true,

            ClockSkew = TimeSpan.FromSeconds(30),

            NameClaimType = "sub",
            RoleClaimType = "role"
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                string? jti = context.Principal?
                    .FindFirst("jti")?
                    .Value;

                if (string.IsNullOrWhiteSpace(jti))
                {
                    context.Fail("Access token JTI bilgisi bulunamadı.");
                    return;
                }

                var sessionRepository = context.HttpContext
                    .RequestServices
                    .GetRequiredService<IRefreshSessionRepository>();

                bool sessionIsActive =
                    await sessionRepository.IsActiveByAccessTokenJtiAsync(
                        jti,
                        context.HttpContext.RequestAborted);

                if (!sessionIsActive)
                {
                    context.Fail(
                        "Access token oturumu geçerli değil veya iptal edilmiş.");
                }
            }
        };
    });

builder.Services.AddOptions<RefreshTokenOptions>().Bind(builder.Configuration.GetSection(RefreshTokenOptions.SectionName)).ValidateDataAnnotations().ValidateOnStart();

builder.Services.AddOptions<PasswordResetTokenOptions>().Bind(builder.Configuration.GetSection(PasswordResetTokenOptions.SectionName)).ValidateDataAnnotations().ValidateOnStart();


builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});


const string frontendCorsPolicy = "Frontend";

string[] allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy(frontendCorsPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
    });
});


builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = async (context, cancellationToken) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds).ToString();
        }

        await context.HttpContext.Response.WriteAsJsonAsync(
            new
            {
                title = "Çok fazla istek",
                status = StatusCodes.Status429TooManyRequests,
                detail = "Kısa sürede çok fazla istek gönderildi. Lütfen daha sonra tekrar deneyin.",
                traceId = context.HttpContext.TraceIdentifier
            }, cancellationToken);
    };

    options.AddPolicy(RateLimitPolicyNames.Login,
        httpContext => RateLimitPartition.GetFixedWindowLimiter(partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown", factory: _ =>
        new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        }));

    options.AddPolicy(RateLimitPolicyNames.Register, httpContext => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.AddPolicy(RateLimitPolicyNames.Refresh, httpContext => RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.AddPolicy(RateLimitPolicyNames.EmailVerification, httpContext => RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.AddPolicy(RateLimitPolicyNames.ResendEmailVerification, httpContext => RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(15),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.AddPolicy(RateLimitPolicyNames.ForgotPassword, httpContext => RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(15),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.AddPolicy(RateLimitPolicyNames.ResetPassword, httpContext => RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(15),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

builder.Services.AddHealthChecks().AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live", "ready"])
    .AddDbContextCheck<AppDbContext>("sql-server", tags: ["ready"]);

string emailProvider = builder.Configuration["Email:Provider"] ?? (builder.Environment.IsDevelopment() ? "Development" : "Smtp");

if (emailProvider.Equals("Development", StringComparison.OrdinalIgnoreCase))
{
    if (!builder.Environment.IsDevelopment())
    {
        throw new InvalidOperationException("DevelopmentEmailSender production ortamında kullanılamaz.");
    }

    builder.Services.AddSingleton<IEmailSender, DevelopmentEmailSender>();
}
else if (emailProvider.Equals("Smtp", StringComparison.OrdinalIgnoreCase))
{
    builder.Services
        .AddOptions<SmtpOptions>()
        .Bind(builder.Configuration.GetSection(SmtpOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
}
else
{
    throw new InvalidOperationException($"Desteklenmeyen e-posta sağlayıcısı: {emailProvider}");
}

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseExceptionHandler();

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";

    if (context.Request.Path.StartsWithSegments("/api/auth"))
    {
        context.Response.Headers["Cache-Control"] = "no-store";
        context.Response.Headers["Pragma"] = "no-cache";
    }

    await next();
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();

    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("Libra API Dokümantasyonu")
            .AddPreferredSecuritySchemes("Bearer")
            .DisableAgent();
    })
    .AllowAnonymous();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors(frontendCorsPolicy);

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = check => check.Tags.Contains("live"), ResponseWriter = WriteHealthResponse }).AllowAnonymous();

app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready"), ResponseWriter = WriteHealthResponse }).AllowAnonymous();

app.Run();

static Task WriteHealthResponse(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json";

    return context.Response.WriteAsJsonAsync(new
    {
        status = report.Status.ToString()
    });
}
