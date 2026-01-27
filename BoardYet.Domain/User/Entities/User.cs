using OrganizationEntity = BoardYet.Domain.Organization.Entities.Organization;
using OrganizationUserEntity = BoardYet.Domain.Organization.Entities.OrganizationUser;
using Microsoft.AspNetCore.Identity;
namespace BoardYet.Domain.User.Entities;

public class User : IdentityUser<int>
{
    public string Name { get; set; } = string.Empty;
    public int? CurrentOrganizationId {  get; set; }
    public DateTime? EmailVerifiedAt { get; set; }

    public OrganizationEntity? CurrentOrganization { get; set; }
    public ICollection<OrganizationUserEntity> OrganizationUsers { get; set; }
    = new List<OrganizationUserEntity>();
    public ICollection<OrganizationEntity> OwnedOrganizations { get; set; }
    = new List<OrganizationEntity>();
}

