using BusinessCollateral.Api.Domain.Entities;
using BusinessCollateral.Api.Domain.Interfaces;
using BusinessCollateral.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessCollateral.Api.Infrastructure.Repositories;

public class MasterRepository : IMasterRepository
{
    private readonly AppDbContext _context;

    public MasterRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Branch>> GetBranchesAsync()
    {
        return await _context.Branches
            .OrderBy(b => b.Name)
            .ToListAsync();
    }
    public async Task<List<Prefix>> GetPrefixesAsync()
    {
        return await _context.Prefixes
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<List<Person_Type>> GetPersonTypesAsync()
    {
        return await _context.Person_Types
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<List<Deposit_Account_Type>> GetDepositAccountTypesAsync()
    {
        return await _context.Deposit_Account_Types
            .OrderBy(d => d.Id)
            .ToListAsync();
    }
}