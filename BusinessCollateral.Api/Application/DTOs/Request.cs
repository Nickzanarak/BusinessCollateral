using System.ComponentModel.DataAnnotations;
namespace BusinessCollateral.Api.Application.DTOs;

public class LoginRequest
{
    [Required(ErrorMessage = "กรุณากรอกชื่อผู้ใช้")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกรหัสผ่าน")]
    public string Password { get; set; } = null!;
}

// ===== สร้างสัญญา (สัญญา + ลูกหนี้) =====

public class CreateContractRequest
{
    [Required(ErrorMessage = "กรุณาเลือกสาขา")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "กรุณากรอกสถานที่จัดทำ")]
    public string Location { get; set; } = null!;

    [Required(ErrorMessage = "กรุณาเลือกวันที่จัดทำ")]
    public DateOnly ContractDate { get; set; }

    [Required(ErrorMessage = "กรุณากรอกข้อมูลลูกหนี้")]
    public DebtorRequest Debtor { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกข้อมูลเงินกู้")]
    public LoanRequest Loan { get; set; } = null!;

    public List<GuarantorRequest> Guarantors { get; set; } = new();

    [Required(ErrorMessage = "กรุณากรอกข้อมูลผู้ลงนาม")]
    public SignatoryRequest Signatory { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกข้อมูลหลักประกัน")]
    public CollateralRequest Collateral { get; set; } = null!;
}

public class DebtorRequest
{
    // ข้อมูลบุคคล
    [Required(ErrorMessage = "กรุณาเลือกประเภทบุคคล")]
    public int PersonTypeId { get; set; }

    [Required(ErrorMessage = "กรุณาเลือกคำนำหน้า")]
    public int PrefixId { get; set; }

    [Required(ErrorMessage = "กรุณากรอกชื่อ")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกนามสกุล")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกเลขบัตรประชาชน")]
    public string IdCardNo { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกกลุ่ม")]
    public string GroupCode { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอก CIF")]
    public string Cif { get; set; } = null!;


    // ที่อยู่ (ครบทุก field ตาม Person entity)
    public string? AddressNo { get; set; }
    public string? Moo { get; set; }
    public string? Building { get; set; }
    public string? RoomNo { get; set; }
    public string? Floor { get; set; }
    public string? Village { get; set; }
    public string? Alley { get; set; }
    public string? Road { get; set; }
    public string? Province { get; set; }
    public string? District { get; set; }
    public string? SubDistrict { get; set; }
    public string? PostalCode { get; set; }
    public string? Phone { get; set; }
    public string? Nationality { get; set; }
}

// ===== เงินกู้  =====
public class LoanRequest
{
    [Required(ErrorMessage = "กรุณากรอกเจ้าหนี้")]
    public string CreditorName { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกเลขที่บัญชีเงินกู้")]
    public string AccountNo { get; set; } = null!;

    [Required(ErrorMessage = "กรุณาเลือกวันที่เปิดบัญชี")]
    public DateOnly OpenDate { get; set; }

    [Required(ErrorMessage = "กรุณากรอกวงเงิน")]
    public decimal CreditLimit { get; set; }

    [Required(ErrorMessage = "กรุณากรอกอัตราดอกเบี้ย")]
    public decimal InterestRate { get; set; }
}

// ===== ผู้ค้ำ/ผู้ให้หลักประกัน =====
public class GuarantorRequest
{
    [Required(ErrorMessage = "กรุณาเลือกประเภทบุคคล")]
    public int PersonTypeId { get; set; }

    [Required(ErrorMessage = "กรุณาเลือกคำนำหน้า")]
    public int PrefixId { get; set; }

    [Required(ErrorMessage = "กรุณากรอกชื่อ")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกนามสกุล")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกเลขบัตรประชาชน")]
    public string IdCardNo { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอก CIF")]
    public string Cif { get; set; } = null!;

    // ที่อยู่ (เหมือน debtor)
    public string? AddressNo { get; set; }
    public string? Moo { get; set; }
    public string? Building { get; set; }
    public string? RoomNo { get; set; }
    public string? Floor { get; set; }
    public string? Village { get; set; }
    public string? Alley { get; set; }
    public string? Road { get; set; }
    public string? Province { get; set; }
    public string? District { get; set; }
    public string? SubDistrict { get; set; }
    public string? PostalCode { get; set; }
    public string? Phone { get; set; }
    public string? Nationality { get; set; }
}

// ===== ผู้ลงนาม =====
public class SignatoryRequest
{
    [Required(ErrorMessage = "กรุณาเลือกผู้รับหลักประกัน")]
    public int ReceiverUserId { get; set; }

    [Required(ErrorMessage = "กรุณาเลือกพยาน")]
    public int Witness1UserId { get; set; }
}

public class CollateralRequest
{
    [Required(ErrorMessage = "กรุณาเลือกประเภทหลักประกัน")]
    public string Type { get; set; } = null!;

    public List<DepositRequest> Deposits { get; set; } = new();
    public List<MachineRequest> Machines { get; set; } = new();
}

public class DepositRequest
{
    [Required(ErrorMessage = "กรุณาเลือกประเภทบัญชี")]
    public int DepositAccountTypeId { get; set; }

    [Required(ErrorMessage = "กรุณากรอกเลขที่บัญชี")]
    public string AccountNo { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกชื่อบัญชี")]
    public string AccountName { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกสาขาเจ้าของบัญชี")]
    public string BranchOwner { get; set; } = null!;

    [Required(ErrorMessage = "กรุณากรอกมูลค่าหลักประกัน")]
    public decimal CollateralValue { get; set; }

    [Required(ErrorMessage = "กรุณากรอกจำนวนที่ใช้เป็นหลักประกัน")]
    public decimal CollateralAmount { get; set; }
}

// ----- เครื่องจักร  -----
public class MachineRequest
{
    public bool IsRegistered { get; set; }   // true=มีทะเบียน, false=ไม่มีทะเบียน

    // ข้อมูลร่วม (ทั้งมี/ไม่มีทะเบียน)
    public string? MachineList { get; set; }      
    public string? MachineType { get; set; }      
    public string? MachineName { get; set; }      
    public string? Brand { get; set; }            
    public string? Model { get; set; }            
    public int? Year { get; set; }                
    public string? SerialNo { get; set; }         
    public int? Quantity { get; set; }            
    public decimal CollateralValue { get; set; }  
    public decimal CollateralAmount { get; set; } 
    public string? Floor { get; set; }
    public string? Village { get; set; }
    public string? Alley { get; set; }
    public string? Road { get; set; }
    public string? Province { get; set; }
    public string? District { get; set; }
    public string? SubDistrict { get; set; }
    public string? PostalCode { get; set; }    
    public string? LocationNo { get; set; } 
    public string? ProductionCountry { get; set; } 
    public int? PurchaseYear { get; set; }          
    public string? AssetGroup { get; set; }         
    public DateOnly? StartDate { get; set; }        
    public decimal? PurchasePrice { get; set; }     
    public string? UsageStatus { get; set; }        
    public string? Remark { get; set; }             

    // เฉพาะ "มีทะเบียน" 
    public string? RegNo { get; set; }          
    public string? IssuingAgency { get; set; }  
    public string? RegType { get; set; }        
    public string? DocNo { get; set; }          
    public DateOnly? RegDate { get; set; }      
    public string? RefDocType { get; set; }
    public string? MachineKind { get; set; }
}