using UserEntity = BoardYet.Domain.User.Entities.User;

namespace BoardYet.Domain.User.Repositories;

public interface IUserRepository
{
    Task<UserEntity?> GetByIdAsync(int id);
    Task<UserEntity?> GetByEmailAsync(string email);
    Task<UserEntity> CreateAsync(UserEntity user);
    Task<UserEntity> UpdateAsync(UserEntity user);
    Task<bool> EmailExistsAsync(string email);
}
