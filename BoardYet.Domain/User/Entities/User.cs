using BoardYet.Domain.Organization.Entities;
using Microsoft.AspNetCore.Identity;
namespace BoardYet.Domain.User.Entities;

public class User : IdentityUser<int>
{
    public string Name { get; set; } = string.Empty;
    public int? CurrentOrganizationId {  get; set; }
    public DateTime? EmailVerifiedAt { get; set; }

    public Organization? CurrentOrganization { get; set; }
    public ICollection<OrganizationUser> OrganizationUsers { get; set; }
    = new List<OrganizationUser>();
    public ICollection<Organization> OwnedOrganizations { get; set; }
    = new List<Organization>();
}

