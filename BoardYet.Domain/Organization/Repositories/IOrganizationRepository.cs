using OrganizationEntity = BoardYet.Domain.Organization.Entities.Organization;

namespace BoardYet.Domain.Organization.Repositories;

public interface IOrganizationRepository
{
    Task<OrganizationEntity?> GetByIdAsync(int id);
    Task<OrganizationEntity?> GetBySubdomainAsync(string subdomain);
    Task<OrganizationEntity> CreateAsync(OrganizationEntity organization);
    Task<OrganizationEntity> UpdateAsync(OrganizationEntity organization);
    Task<bool> SubdomainExistsAsync(string subdomain);
}