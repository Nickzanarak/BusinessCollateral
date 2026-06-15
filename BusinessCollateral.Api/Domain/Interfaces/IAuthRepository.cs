using BusinessCollateral.Api.Domain.Entities;

namespace BusinessCollateral.Api.Domain.Interfaces;

public interface IAuthRepository
{
    Task<User?> GetByUsernameAsync(string username);
}