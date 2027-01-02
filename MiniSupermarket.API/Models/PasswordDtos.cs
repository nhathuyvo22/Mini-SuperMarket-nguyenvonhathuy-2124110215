namespace MiniSupermarket.API.Models
{
    public class ResetPasswordDto
    {
        public string? NewPassword { get; set; }
        public string? ConfirmPassword { get; set; }
    }

    public class ChangePasswordDto : ResetPasswordDto
    {
        public string? CurrentPassword { get; set; }
    }

    internal static class PasswordPolicy
    {
        public static string? Validate(string? password, string? confirmation)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8 || password.Length > 128)
                return "Mật khẩu mới phải có từ 8 đến 128 ký tự.";
            if (!string.Equals(password, confirmation, StringComparison.Ordinal))
                return "Xác nhận mật khẩu mới không khớp.";
            return null;
        }
    }
}
