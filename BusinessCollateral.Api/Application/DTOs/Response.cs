namespace BusinessCollateral.Api.Application.DTOs;

public class BranchDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}

public class PrefixDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}

public class PersonTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}

public class DepositAccountTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}

public class LoginResponse
{
    public string Token { get; set; } = null!;
    public int UserId { get; set; }
    public string Username { get; set; } = null!;
    public string FullName { get; set; } = null!;
}

public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
}

public class ContractListDto
{
    public int Id { get; set; }                  
    public string? BranchName { get; set; }      
    public string? DebtorName { get; set; }      
    public string? Cif { get; set; }             
    public string? CreatedByName { get; set; }   
    public DateTime? CreateDate { get; set; }    
}

public class ContractDetailDto
{
    public int Id { get; set; }
    public string? BranchName { get; set; }
    public string? Location { get; set; }
    public DateOnly? ContractDate { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime? CreateDate { get; set; }

    public PersonDto? Debtor { get; set; }
    public LoanDto? Loan { get; set; }
    public List<PersonDto> Guarantors { get; set; } = new();
    public SignatoryDto? Signatory { get; set; }

    public string CollateralType { get; set; } = "";   // "deposit" / "machine" / ""
    public List<DepositDto> Deposits { get; set; } = new();
    public List<MachineDto> Machines { get; set; } = new();

    public decimal TotalCollateralAmount { get; set; }       // ยอดรวม (บาท)
    public string TotalCollateralAmountText { get; set; } = ""; // ยอดรวม (ตัวอักษร)
}

public class PersonDto
{
    public int Id { get; set; }
    public string? PrefixName { get; set; }
    public string? FullName { get; set; }
    public string? IdCardNo { get; set; }
    public string? GroupCode { get; set; }
    public string? Cif { get; set; }
    public string? Province { get; set; }
}

public class LoanDto
{
    public string? CreditorName { get; set; }
    public string? AccountNo { get; set; }
    public DateOnly? OpenDate { get; set; }
    public decimal? CreditLimit { get; set; }
    public string? AmountText { get; set; }
    public decimal? InterestRate { get; set; }
}

public class SignatoryDto
{
    public string? ReceiverName { get; set; }
    public string? Witness1Name { get; set; }
}

public class DepositDto
{
    public string? AccountTypeName { get; set; }
    public string? AccountNo { get; set; }
    public string? AccountName { get; set; }
    public string? BranchOwner { get; set; }
    public decimal? CollateralValue { get; set; }
    public decimal? CollateralAmount { get; set; }
    public string? CollateralAmountText { get; set; }
}

public class MachineDto
{
    public bool IsRegistered { get; set; }
    public string? MachineName { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int? Quantity { get; set; }
    public decimal? CollateralValue { get; set; }
    public decimal? CollateralAmount { get; set; }
    public string? CollateralAmountText { get; set; }
    public string? RegNo { get; set; }   // null ถ้าไม่มีทะเบียน
}