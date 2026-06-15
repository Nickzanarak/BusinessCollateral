using BusinessCollateral.Api.Domain.Entities;
using BusinessCollateral.Api.Domain.Interfaces;
using BusinessCollateral.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessCollateral.Api.Infrastructure.Repositories;

public class ContractRepository : IContractRepository
{
    private readonly AppDbContext _context;

    public ContractRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateContractWithDetailsAsync(
        Contract contract,
        Person debtorPerson,
        Loan_Account loan,
        List<Person> guarantorPersons,
        Signatory signatory,
        List<Collateral_Deposit> deposits,
        List<Collateral_Machine_Registered> machinesRegistered,
        List<Collateral_Machine_Unregistered> machinesUnregistered)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // 1. สัญญา
            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            // 2. ลูกหนี้ + Debtor
            _context.People.Add(debtorPerson);
            await _context.SaveChangesAsync();

            _context.Debtors.Add(new Debtor
            {
                Contract_Id = contract.Id,
                Person_Id = debtorPerson.Id,
                CreatedAt = DateTime.Now
            });

            // 3. เงินกู้
            loan.Contract_Id = contract.Id;
            _context.Loan_Accounts.Add(loan);

            // 4. ผู้ค้ำหลายคน
            foreach (var guarantorPerson in guarantorPersons)
            {
                _context.People.Add(guarantorPerson);
                await _context.SaveChangesAsync();

                _context.Guarantors.Add(new Guarantor
                {
                    Contract_Id = contract.Id,
                    Person_Id = guarantorPerson.Id,
                    CreatedAt = DateTime.Now
                });
            }

            // 5. ผู้ลงนาม
            signatory.Contract_Id = contract.Id;
            _context.Signatories.Add(signatory);

            // 6. หลักประกัน — เงินฝาก (วนใส่ Contract_Id ทุกชิ้น)
            foreach (var deposit in deposits)
            {
                deposit.Contract_Id = contract.Id;
                _context.Collateral_Deposits.Add(deposit);
            }

            // 7. หลักประกัน — เครื่องจักรมีทะเบียน
            foreach (var machine in machinesRegistered)
            {
                machine.Contract_Id = contract.Id;
                _context.Collateral_Machine_Registereds.Add(machine);
            }

            // 8. หลักประกัน — เครื่องจักรไม่มีทะเบียน
            foreach (var machine in machinesUnregistered)
            {
                machine.Contract_Id = contract.Id;
                _context.Collateral_Machine_Unregistereds.Add(machine);
            }

            // บันทึกที่เหลือทั้งหมด
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            return contract.Id;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<Contract>> GetAllAsync()
    {
        return await _context.Contracts
            .Where(c => !c.IsDeleted)
            .Include(c => c.Branch)                          
            .Include(c => c.CreateByNavigation)              
            .Include(c => c.Debtors)                         
                .ThenInclude(d => d.Person)                  
            .OrderByDescending(c => c.CreateDate)            
            .ToListAsync();
    }

    public async Task<Contract?> GetByIdAsync(int id)
    {
        return await _context.Contracts
            .Include(c => c.Branch)
            .Include(c => c.CreateByNavigation)
            .Include(c => c.Debtors).ThenInclude(d => d.Person).ThenInclude(p => p.Prefix)
            .Include(c => c.Guarantors).ThenInclude(g => g.Person).ThenInclude(p => p.Prefix)
            .Include(c => c.Loan_Accounts)
            .Include(c => c.Signatories).ThenInclude(s => s.Receiver_User)
            .Include(c => c.Signatories).ThenInclude(s => s.Witness1_User)
            .Include(c => c.Collateral_Deposits).ThenInclude(cd => cd.Deposit_Account_Type)
            .Include(c => c.Collateral_Machine_Registereds)
            .Include(c => c.Collateral_Machine_Unregistereds)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task SoftDeleteAsync(int id)
    {
        var contract = await _context.Contracts.FindAsync(id);
        if (contract != null)
        { 
            contract.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }
}