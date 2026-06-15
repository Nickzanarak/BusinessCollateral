using BusinessCollateral.Api.Domain.Entities;
using BusinessCollateral.Api.Domain.Interfaces;
using BusinessCollateral.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessCollateral.Api.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _context.Users
            .OrderBy(u => u.First_Name)
            .ToListAsync();
    }
}