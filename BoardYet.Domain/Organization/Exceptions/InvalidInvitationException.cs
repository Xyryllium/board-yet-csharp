namespace BoardYet.Domain.Organization.Exceptions;

public class InvalidInvitationException : Exception
{
    public InvalidInvitationException()
        : base("Invitation not found.") { }
}