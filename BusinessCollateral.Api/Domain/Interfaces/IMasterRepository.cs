using BusinessCollateral.Api.Domain.Entities;

namespace BusinessCollateral.Api.Domain.Interfaces;

public interface IMasterRepository
{
    Task<List<Branch>> GetBranchesAsync();
    Task<List<Prefix>> GetPrefixesAsync();
    Task<List<Person_Type>> GetPersonTypesAsync();
    Task<List<Deposit_Account_Type>> GetDepositAccountTypesAsync();
}