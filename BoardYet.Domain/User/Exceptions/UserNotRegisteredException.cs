namespace BoardYet.Domain.User.Exceptions;

public class UserNotRegisteredException: Exception
{
    public UserNotRegisteredException()
        : base("User not registered") {}

    public UserNotRegisteredException(string email)
        : base($"User with email {email} not registered") { }

    public static UserNotRegisteredException WithEmail(string email) 
        => new(email);
}