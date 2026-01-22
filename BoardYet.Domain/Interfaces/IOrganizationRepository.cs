using BoardYet.Domain.Entities;

namespace BoardYet.Domain.Interfaces;

public interface IOrganizationRepository
{
    Task<Organization?> GetByIdAsync(int id);
    Task<Organization?> GetBySubdomainAsync(string subdomain);
    Task<Organization> CreateAsync(Organization organization);
    Task<Organization> UpdateAsync(Organization organization);
    Task<bool> SubdomainExistsAsync(string subdomain);
}