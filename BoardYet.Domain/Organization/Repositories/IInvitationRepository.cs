using OrganizationInvitation = BoardYet.Domain.Organization.Entities.OrganizationInvitation;
using OrganizationEntity = BoardYet.Domain.Organization.Entities.Organization;

namespace BoardYet.Domain.Organization.Repositories;

public interface IInvitationRepository
{
    Task<OrganizationInvitation?> GetByTokenAsync(string token);
    Task<OrganizationInvitation> CreateAsync(OrganizationInvitation invitation);
    Task<OrganizationInvitation> UpdateStatusAsync(string token, string status);
    Task<OrganizationEntity> GetOrganizationByInvitationAsync(string token);
}
