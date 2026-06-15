using BusinessCollateral.Api.Domain.Entities;

namespace BusinessCollateral.Api.Domain.Interfaces;

public interface IUserRepository
{
    Task<List<User>> GetAllAsync();
}