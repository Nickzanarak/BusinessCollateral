using BusinessCollateral.Api.Domain.Entities;
using BusinessCollateral.Api.Domain.Interfaces;
using BusinessCollateral.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessCollateral.Api.Infrastructure.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _context;

    public AuthRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username);
    }
}