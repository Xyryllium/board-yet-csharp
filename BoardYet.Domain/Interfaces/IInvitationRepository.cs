using BoardYet.Domain.Entities;

namespace BoardYet.Domain.Interfaces;

public interface IInvitationRepository
{
    Task<OrganizationInvitation?> GetByTokenAsync(string token);
    Task<OrganizationInvitation> CreateAsync(OrganizationInvitation invitation);
    Task<OrganizationInvitation> UpdateStatusAsync(string token, string status);
    Task<Organization> GetOrganizationByInvitationAsync(string token);
}
