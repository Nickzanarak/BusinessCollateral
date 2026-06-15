using BusinessCollateral.Api.Application.DTOs;
using BusinessCollateral.Api.Domain.Interfaces;

namespace BusinessCollateral.Api.Application.UseCases;

public class MasterUseCases
{
    private readonly IMasterRepository _masterRepository;

    public MasterUseCases(IMasterRepository masterRepository)
    {
        _masterRepository = masterRepository;
    }

    public async Task<List<BranchDto>> GetBranchesAsync()
    {
        var branches = await _masterRepository.GetBranchesAsync();

        return branches
            .Select(b => new BranchDto
            {
                Id = b.Id,
                Name = b.Name
            })
            .ToList();
    }
    
    public async Task<List<PrefixDto>> GetPrefixesAsync()
    {
        var prefixes = await _masterRepository.GetPrefixesAsync();
        return prefixes
            .Select(p => new PrefixDto { Id = p.Id, Name = p.Name })
            .ToList();
    }

    public async Task<List<PersonTypeDto>> GetPersonTypesAsync()
    {
        var personTypes = await _masterRepository.GetPersonTypesAsync();
        return personTypes
            .Select(p => new PersonTypeDto { Id = p.Id, Name = p.Name })
            .ToList();
    }

    public async Task<List<DepositAccountTypeDto>> GetDepositAccountTypesAsync()
    {
        var depositAccountTypes = await _masterRepository.GetDepositAccountTypesAsync();
        return depositAccountTypes
            .Select(d => new DepositAccountTypeDto { Id = d.Id, Name = d.Name })
            .ToList();
    }
}