using BoardYet.Domain.Organization.Entities;

namespace BoardYet.Domain.Organization.Repositories;

public interface IInvitationRepository
{
    Task<OrganizationInvitation?> GetByTokenAsync(string token);
    Task<OrganizationInvitation> CreateAsync(OrganizationInvitation invitation);
    Task<OrganizationInvitation> UpdateStatusAsync(string token, string status);
    Task<Organization> GetOrganizationByInvitationAsync(string token);
}
