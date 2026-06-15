using BusinessCollateral.Api.Application.DTOs;
using BusinessCollateral.Api.Domain.Interfaces;

namespace BusinessCollateral.Api.Application.UseCases;

public class UserUseCases
{
    private readonly IUserRepository _userRepository;

    public UserUseCases(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();

        return users
            .Select(u => new UserDto
            {
                Id = u.Id,
                FullName = $"{u.First_Name} {u.Last_Name}".Trim()
            })
            .ToList();
    }

    
}