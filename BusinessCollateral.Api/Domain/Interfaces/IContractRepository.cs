using BusinessCollateral.Api.Domain.Entities;

namespace BusinessCollateral.Api.Domain.Interfaces;

public interface IContractRepository
{
    Task<int> CreateContractWithDetailsAsync(
        Contract contract,
        Person debtorPerson,
        Loan_Account loan,
        List<Person> guarantorPersons,
        Signatory signatory,
        List<Collateral_Deposit> deposits,
        List<Collateral_Machine_Registered> machinesRegistered,
        List<Collateral_Machine_Unregistered> machinesUnregistered
        
    );
    
    Task<List<Contract>> GetAllAsync();
    Task<Contract?> GetByIdAsync(int id);
    Task SoftDeleteAsync(int id);
    
}