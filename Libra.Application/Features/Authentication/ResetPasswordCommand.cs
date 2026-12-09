namespace Libra.Application.Features.Authentication
{
    public sealed record ResetPasswordCommand(string Token, string NewPassword);
}
