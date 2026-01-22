using BoardYet.Domain.Entities;

namespace BoardYet.Domain.Interfaces;

public interface IPasswordResetRepository
{
    Task CreateOrUpdateAsync(string email, string token);
    Task<PasswordReset?> GetByEmailAsync(string email);
    Task DeleteByEmailAsync(string email);
}
