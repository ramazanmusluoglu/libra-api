namespace Libra.Api.RateLimiting
{
    public static class RateLimitPolicyNames
    {
        public const string Login = "login";
        public const string Register = "register";
        public const string Refresh = "refresh";
        public const string EmailVerification = "email-verification";
        public const string ResendEmailVerification = "resend-email-verification";
        public const string ForgotPassword = "forgot-password";
        public const string ResetPassword = "reset-password";
    }
}
