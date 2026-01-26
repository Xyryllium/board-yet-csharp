using BoardYet.Domain.PasswordReset.Entities;

namespace BoardYet.Domain.PasswordReset.Repositories;

public interface IPasswordResetRepository
{
    Task CreateOrUpdateAsync(string email, string token);
    Task<PasswordReset?> GetByEmailAsync(string email);
    Task DeleteByEmailAsync(string email);
}
