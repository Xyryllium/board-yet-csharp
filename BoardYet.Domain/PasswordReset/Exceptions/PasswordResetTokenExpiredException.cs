namespace BoardYet.Domain.PasswordReset.Exceptions;

public class PasswordResetTokenExpiredException: Exception
{
    public PasswordResetTokenExpiredException()
        : base("Password reset token expired") {}

    public PasswordResetTokenExpiredException(string email)
        : base($"Password reset token for email {email} expired") { }

    public static PasswordResetTokenExpiredException WithEmail(string email) 
        => new(email);
}