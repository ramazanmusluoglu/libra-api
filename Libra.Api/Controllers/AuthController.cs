using Libra.Api.Contracts.Authentication;
using Libra.Api.RateLimiting;
using Libra.Application.Features.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace Libra.Api.Controllers
{
    /// <summary>
    /// Kimlik doğrulama ve oturum yönetimi işlemleri.
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController : ControllerBase
    {
        private readonly RegisterHandler _registerHandler;
        private readonly LoginHandler _loginHandler;
        private readonly RefreshHandler _refreshHandler;
        private readonly LogoutHandler _logoutHandler;
        private readonly VerifyEmailHandler _verifyEmailHandler;
        private readonly ResendEmailVerificationHandler _resendEmailVerificationHandler;
        private readonly ForgotPasswordHandler _forgotPasswordHandler;
        private readonly ResetPasswordHandler _resetPasswordHandler;

        public AuthController(
            RegisterHandler registerHandler,
            LoginHandler loginHandler,
            RefreshHandler refreshHandler,
            LogoutHandler logoutHandler,
            VerifyEmailHandler verifyEmailHandler,
            ResendEmailVerificationHandler resendEmailVerificationHandler,
            ForgotPasswordHandler forgotPasswordHandler,
            ResetPasswordHandler resetPasswordHandler)
        {
            _registerHandler = registerHandler;
            _loginHandler = loginHandler;
            _refreshHandler = refreshHandler;
            _logoutHandler = logoutHandler;
            _verifyEmailHandler = verifyEmailHandler;
            _resendEmailVerificationHandler = resendEmailVerificationHandler;
            _forgotPasswordHandler = forgotPasswordHandler;
            _resetPasswordHandler = resetPasswordHandler;
        }

        /// <summary>Yeni bir kullanıcı hesabı oluşturur.</summary>
        [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicyNames.Register)]
        [HttpPost("register")]
        public async Task<ActionResult<RegisterResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
        {
            var command = new RegisterCommand(request.FirstName, request.LastName, request.Email, request.Password);

            int id = await _registerHandler.HandleAsync(command, cancellationToken);

            var response = new RegisterResponse(id);

            return StatusCode(StatusCodes.Status201Created, response);
        }

        /// <summary>Kullanıcının giriş yapmasını ve token almasını sağlar.</summary>
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicyNames.Login)]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
        {
            var command = new LoginCommand(request.Email, request.Password);

            var result = await _loginHandler.HandleAsync(command, cancellationToken);

            var response = new LoginResponse(
                result.AccessToken,
                result.AccessTokenExpiresAtUtc,
                result.RefreshToken,
                result.RefreshTokenExpiresAtUtc);

            return Ok(response);
        }

        /// <summary>Giriş yapmış kullanıcının kimlik bilgilerini getirir.</summary>
        [ProducesResponseType(typeof(CurrentUserResponse), StatusCodes.Status200OK)]
        [Authorize]
        [HttpGet("me")]
        public ActionResult<CurrentUserResponse> GetCurrentUser()
        {
            int userId = int.Parse(User.FindFirstValue("sub")!);

            string email = User.FindFirstValue("email")!;

            string role = User.FindFirstValue("role")!;

            return Ok(new CurrentUserResponse(userId, email, role));
        }

        /// <summary>
        /// Refresh token kullanarak yeni token çifti üretir ve önceki oturumu geçersiz kılar.
        /// </summary>
        [ProducesResponseType(typeof(RefreshResponse), StatusCodes.Status200OK)]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicyNames.Refresh)]
        [HttpPost("refresh")]
        public async Task<ActionResult<RefreshResponse>> Refresh(RefreshRequest request, CancellationToken cancellationToken)
        {
            var command = new RefreshCommand(request.RefreshToken);

            var result = await _refreshHandler.HandleAsync(command, cancellationToken);

            var response = new RefreshResponse(
                result.AccessToken,
                result.AccessTokenExpiresAtUtc,
                result.RefreshToken,
                result.RefreshTokenExpiresAtUtc);

            return Ok(response);
        }

        /// <summary>
        /// Oturumu sonlandırır ve bağlı access/refresh tokenlarını geçersiz kılar.
        /// </summary>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(LogoutRequest request, CancellationToken cancellationToken)
        {
            var command = new LogoutCommand(request.RefreshToken);

            await _logoutHandler.HandleAsync(command, cancellationToken);

            return NoContent();
        }

        /// <summary>Kullanıcının e-posta adresini doğrular.</summary>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicyNames.EmailVerification)]
        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail(VerifyEmailRequest request, CancellationToken cancellationToken)
        {
            var command = new VerifyEmailCommand(request.Token);

            await _verifyEmailHandler.HandleAsync(command, cancellationToken);

            return NoContent();
        }

        /// <summary>
        /// E-posta doğrulama mesajını yeniden gönderir.
        /// Kullanıcı bulunmasa bile aynı cevabı döndürür.
        /// </summary>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicyNames.ResendEmailVerification)]
        [HttpPost("resend-email-verification")]
        public async Task<IActionResult>
            ResendEmailVerification(ResendEmailVerificationRequest request, CancellationToken cancellationToken)
        {
            var command = new ResendEmailVerificationCommand(request.Email);

            await _resendEmailVerificationHandler.HandleAsync(command, cancellationToken);

            return NoContent();
        }

        /// <summary>
        /// Parola sıfırlama mesajı gönderir.
        /// Kullanıcı bulunmasa bile aynı cevabı döndürür.
        /// </summary>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicyNames.ForgotPassword)]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
            ForgotPasswordRequest request,
            CancellationToken cancellationToken)
        {
            var command = new ForgotPasswordCommand(request.Email);

            await _forgotPasswordHandler.HandleAsync(command, cancellationToken);

            return NoContent();
        }

        /// <summary>
        /// Geçerli parola sıfırlama tokenı ile yeni parola belirler.
        /// </summary>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicyNames.ResetPassword)]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest request, CancellationToken cancellationToken)
        {
            var command = new ResetPasswordCommand(request.Token, request.NewPassword);

            await _resetPasswordHandler.HandleAsync(command, cancellationToken);

            return NoContent();
        }
    }
}
