using BoardYet.Domain.Organization.Entities;

namespace BoardYet.Domain.Organization.Repositories;

public interface IOrganizationRepository
{
    Task<Organization?> GetByIdAsync(int id);
    Task<Organization?> GetBySubdomainAsync(string subdomain);
    Task<Organization> CreateAsync(Organization organization);
    Task<Organization> UpdateAsync(Organization organization);
    Task<bool> SubdomainExistsAsync(string subdomain);
}