namespace BoardYet.Domain.Organization.Exceptions;

public class OrganizationNotFoundException: Exception
{
    public OrganizationNotFoundException()
        : base("Organization not found") {}

    public OrganizationNotFoundException(int organizationId)
        : base($"Organization with ID {organizationId} not found") { }

    public static OrganizationNotFoundException WithId(int organizationId) 
        => new(organizationId);
}