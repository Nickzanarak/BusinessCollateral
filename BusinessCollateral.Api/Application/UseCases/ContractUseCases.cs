using BusinessCollateral.Api.Application.DTOs;
using BusinessCollateral.Api.Domain.Entities;
using BusinessCollateral.Api.Domain.Interfaces;
using GreatFriends.ThaiBahtText;

namespace BusinessCollateral.Api.Application.UseCases;

public class ContractUseCases
{
    private readonly IContractRepository _contractRepository;

    public ContractUseCases(IContractRepository contractRepository)
    {
        _contractRepository = contractRepository;
    }


    public async Task<int> CreateContractAsync(CreateContractRequest request, int currentUserId)
    {

        //ตรวจสอบกฎทางธุรกิจ

        // 1. ต้องมีผู้ค้ำอย่างน้อย 1 คน
        if (request.Guarantors == null || request.Guarantors.Count == 0)
            throw new ArgumentException("ต้องมีผู้ให้หลักประกันอย่างน้อย 1 คน");



        // 2. หลักประกัน — ตรวจประเภทและต้องมีของจริง
        var col = request.Collateral;
        if (col.Type == "deposit")
        {
            if (col.Deposits == null || col.Deposits.Count == 0)
                throw new ArgumentException("กรุณากรอกข้อมูลหลักประกันเงินฝากอย่างน้อย 1 รายการ");
        }
        else if (col.Type == "machine")
        {
            if (col.Machines == null || col.Machines.Count == 0)
                throw new ArgumentException("กรุณากรอกข้อมูลหลักประกันเครื่องจักรอย่างน้อย 1 รายการ");
        }
        else
        {
            throw new ArgumentException("ประเภทหลักประกันไม่ถูกต้อง (ต้องเป็น deposit หรือ machine)");
        }


        // 3. ตัวเลข id ต้องมากกว่า 0
        if (request.BranchId <= 0)
            throw new ArgumentException("กรุณาเลือกสาขา");
        if (request.Signatory.Witness1UserId <= 0)
            throw new ArgumentException("กรุณาเลือกพยาน");


        //เมื่อมันผ่านเงื่อนไขหมดแล้วถึงจะ สร้างสัญญาได้
        
        // 1. สัญญา
        var contract = new Contract
        {
            Branch_Id = request.BranchId,
            Location = request.Location,
            Contract_Date = request.ContractDate,
            CreateBy = currentUserId,
            CreateDate = DateTime.Now
        };

        // 2. ลูกหนี้
        var d = request.Debtor;
        var debtorPerson = new Person
        {
            Person_Type_Id = d.PersonTypeId,
            Prefix_Id = d.PrefixId,
            First_Name = d.FirstName,
            Last_Name = d.LastName,
            Id_Card_No = d.IdCardNo,
            Group_Code = d.GroupCode,
            Cif = d.Cif,
            Address_No = d.AddressNo,
            Moo = d.Moo,
            Building = d.Building,
            Room_No = d.RoomNo,
            Floor = d.Floor,
            Village = d.Village,
            Alley = d.Alley,
            Road = d.Road,
            Province = d.Province,
            District = d.District,
            Sub_District = d.SubDistrict,
            Postal_Code = d.PostalCode,
            Phone = d.Phone,
            Nationality = d.Nationality,
            CreatedAt = DateTime.Now
        };

        // 3. เงินกู้
        var l = request.Loan;
        var loan = new Loan_Account
        {
            Creditor_Name = l.CreditorName,
            Account_No = l.AccountNo,
            Open_Date = l.OpenDate,
            Credit_Limit = l.CreditLimit,
            Amount_Text = l.CreditLimit.ThaiBahtText(),
            Interest_Rate = l.InterestRate,
            CreatedAt = DateTime.Now
        };

        // 4. ผู้ค้ำหลายคน
        var guarantorPersons = request.Guarantors
            .Select(g => new Person
            {
                Person_Type_Id = g.PersonTypeId,
                Prefix_Id = g.PrefixId,
                First_Name = g.FirstName,
                Last_Name = g.LastName,
                Id_Card_No = g.IdCardNo,
                Cif = g.Cif,
                Address_No = g.AddressNo,
                Moo = g.Moo,
                Building = g.Building,
                Room_No = g.RoomNo,
                Floor = g.Floor,
                Village = g.Village,
                Alley = g.Alley,
                Road = g.Road,
                Province = g.Province,
                District = g.District,
                Sub_District = g.SubDistrict,
                Postal_Code = g.PostalCode,
                Phone = g.Phone,
                Nationality = g.Nationality,
                CreatedAt = DateTime.Now
            })
            .ToList();

        // 5. ผู้ลงนาม
        var signatory = new Signatory
        {
            Receiver_User_Id = request.Signatory.ReceiverUserId,
            Witness1_User_Id = request.Signatory.Witness1UserId,
            CreatedAt = DateTime.Now
        };

        // 6. หลักประกัน — แยกตามประเภท
        var deposits = new List<Collateral_Deposit>();
        var machinesRegistered = new List<Collateral_Machine_Registered>();
        var machinesUnregistered = new List<Collateral_Machine_Unregistered>();

        var c = request.Collateral;

        if (c.Type == "deposit")
        {
            // เงินฝาก — วน map ทุกชิ้น
            deposits = c.Deposits
                .Select(dep => new Collateral_Deposit
                {
                    Deposit_Account_Type_Id = dep.DepositAccountTypeId,
                    Account_No = dep.AccountNo,
                    Account_Name = dep.AccountName,
                    Branch_Owner = dep.BranchOwner,
                    Collateral_Value = dep.CollateralValue,
                    Collateral_Value_Text = dep.CollateralValue.ThaiBahtText(),
                    Collateral_Amount = dep.CollateralAmount,
                    Collateral_Amount_Text = dep.CollateralAmount.ThaiBahtText(),
                    CreatedAt = DateTime.Now
                })
                .ToList();
        }
        else if (c.Type == "machine")
        {
            // เครื่องจักร — แยกมีทะเบียน/ไม่มีทะเบียน
            foreach (var m in c.Machines)
            {
                if (m.IsRegistered)
                {
                    machinesRegistered.Add(new Collateral_Machine_Registered
                    {
                        Machine_List = m.MachineList,
                        Machine_Type = m.MachineType,
                        Machine_Name = m.MachineName,
                        Brand = m.Brand,
                        Model = m.Model,
                        Year = m.Year,
                        Serial_No = m.SerialNo,
                        Quantity = m.Quantity,
                        Collateral_Value = m.CollateralValue,
                        Collateral_Value_Text = m.CollateralValue.ThaiBahtText(),
                        Collateral_Amount = m.CollateralAmount,
                        Collateral_Amount_Text = m.CollateralAmount.ThaiBahtText(),
                        Floor = m.Floor,
                        Village = m.Village,
                        Alley = m.Alley,
                        Road = m.Road,
                        Province = m.Province,
                        District = m.District,
                        Sub_District = m.SubDistrict,
                        Postal_Code = m.PostalCode,
                        Location_No = m.LocationNo,
                        Production_Country = m.ProductionCountry,
                        Purchase_Year = m.PurchaseYear,
                        Asset_Group = m.AssetGroup,
                        Start_Date = m.StartDate,
                        Purchase_Price = m.PurchasePrice,
                        Usage_Status = m.UsageStatus,
                        Remark = m.Remark,
                        // เฉพาะมีทะเบียน
                        Reg_No = m.RegNo,
                        Issuing_Agency = m.IssuingAgency,
                        Reg_Type = m.RegType,
                        Doc_No = m.DocNo,
                        Reg_Date = m.RegDate,
                        CreatedAt = DateTime.Now
                    });
                }
                else
                {
                    machinesUnregistered.Add(new Collateral_Machine_Unregistered
                    {
                        Machine_List = m.MachineList,
                        Machine_Type = m.MachineType,
                        Machine_Name = m.MachineName,
                        Brand = m.Brand,
                        Model = m.Model,
                        Year = m.Year,
                        Serial_No = m.SerialNo,
                        Quantity = m.Quantity,
                        Collateral_Value = m.CollateralValue,
                        Collateral_Value_Text = m.CollateralValue.ThaiBahtText(),
                        Collateral_Amount = m.CollateralAmount,
                        Collateral_Amount_Text = m.CollateralAmount.ThaiBahtText(),
                        Floor = m.Floor,
                        Village = m.Village,
                        Alley = m.Alley,
                        Road = m.Road,
                        Province = m.Province,
                        District = m.District,
                        Sub_District = m.SubDistrict,
                        Postal_Code = m.PostalCode,
                        Location_No = m.LocationNo,          
                        Ref_Doc_Type = m.RefDocType,
                        Machine_Kind = m.MachineKind,
                        Production_Country = m.ProductionCountry,
                        Purchase_Year = m.PurchaseYear,
                        Asset_Group = m.AssetGroup,
                        Start_Date = m.StartDate,
                        Purchase_Price = m.PurchasePrice,
                        Usage_Status = m.UsageStatus,
                        Remark = m.Remark,
                        CreatedAt = DateTime.Now
                    });
                }
            }
        }

        // 7. สั่ง repository บันทึกทั้งหมด
        return await _contractRepository.CreateContractWithDetailsAsync(
            contract, debtorPerson, loan, guarantorPersons, signatory,
            deposits, machinesRegistered, machinesUnregistered);
    }

    public async Task<List<ContractListDto>> GetAllAsync()
    {
        var contracts = await _contractRepository.GetAllAsync();

        return contracts
            .Select(c =>
            {
                // หาลูกหนี้คนแรก (1 สัญญามีลูกหนี้ 1 คน)
                var debtorPerson = c.Debtors.FirstOrDefault()?.Person;

                return new ContractListDto
                {
                    Id = c.Id,
                    BranchName = c.Branch?.Name,
                    DebtorName = debtorPerson != null
                        ? $"{debtorPerson.First_Name} {debtorPerson.Last_Name}".Trim()
                        : null,
                    Cif = debtorPerson?.Cif,
                    CreatedByName = c.CreateByNavigation != null
                        ? $"{c.CreateByNavigation.First_Name} {c.CreateByNavigation.Last_Name}".Trim()
                        : null,
                    CreateDate = c.CreateDate
                };
            })
            .ToList();
    }

    public async Task<ContractDetailDto?> GetByIdAsync(int id)
    {
        var c = await _contractRepository.GetByIdAsync(id);
        if (c == null) return null;

        var debtorP = c.Debtors.FirstOrDefault()?.Person;
        var loan = c.Loan_Accounts.FirstOrDefault();
        var sig = c.Signatories.FirstOrDefault();

        // หลักประกัน — ดูว่ามีประเภทไหน
        var deposits = c.Collateral_Deposits.Select(d => new DepositDto
        {
            AccountTypeName = d.Deposit_Account_Type?.Name,
            AccountNo = d.Account_No,
            AccountName = d.Account_Name,
            BranchOwner = d.Branch_Owner,
            CollateralValue = d.Collateral_Value,
            CollateralAmount = d.Collateral_Amount,
            CollateralAmountText = d.Collateral_Amount_Text
        }).ToList();

        var machines = new List<MachineDto>();
        machines.AddRange(c.Collateral_Machine_Registereds.Select(m => new MachineDto
        {
            IsRegistered = true,
            MachineName = m.Machine_Name, Brand = m.Brand, Model = m.Model,
            Quantity = m.Quantity,
            CollateralValue = m.Collateral_Value, CollateralAmount = m.Collateral_Amount,
            CollateralAmountText = m.Collateral_Amount_Text, RegNo = m.Reg_No
        }));
        machines.AddRange(c.Collateral_Machine_Unregistereds.Select(m => new MachineDto
        {
            IsRegistered = false,
            MachineName = m.Machine_Name, Brand = m.Brand, Model = m.Model,
            Quantity = m.Quantity,
            CollateralValue = m.Collateral_Value, CollateralAmount = m.Collateral_Amount,
            CollateralAmountText = m.Collateral_Amount_Text, RegNo = null
        }));

        string collateralType = deposits.Count > 0 ? "deposit"
                              : machines.Count > 0 ? "machine" : "";

        // ยอดรวม = SUM(Collateral_Amount) ของประเภทที่มี
        decimal total = deposits.Sum(d => d.CollateralAmount ?? 0)
                      + machines.Sum(m => m.CollateralAmount ?? 0);

        return new ContractDetailDto
        {
            Id = c.Id,
            BranchName = c.Branch?.Name,
            Location = c.Location,
            ContractDate = c.Contract_Date,
            CreatedByName = c.CreateByNavigation != null
                ? $"{c.CreateByNavigation.First_Name} {c.CreateByNavigation.Last_Name}".Trim() : null,
            CreateDate = c.CreateDate,

            Debtor = debtorP == null ? null : new PersonDto
            {
                Id = debtorP.Id, PrefixName = debtorP.Prefix?.Name,
                FullName = $"{debtorP.First_Name} {debtorP.Last_Name}".Trim(),
                IdCardNo = debtorP.Id_Card_No, GroupCode = debtorP.Group_Code,
                Cif = debtorP.Cif, Province = debtorP.Province
            },
            Loan = loan == null ? null : new LoanDto
            {
                CreditorName = loan.Creditor_Name, AccountNo = loan.Account_No,
                OpenDate = loan.Open_Date, CreditLimit = loan.Credit_Limit,
                AmountText = loan.Amount_Text, InterestRate = loan.Interest_Rate
            },
            Guarantors = c.Guarantors.Select(g => new PersonDto
            {
                Id = g.Person.Id, PrefixName = g.Person.Prefix?.Name,
                FullName = $"{g.Person.First_Name} {g.Person.Last_Name}".Trim(),
                IdCardNo = g.Person.Id_Card_No, Cif = g.Person.Cif,
                Province = g.Person.Province
            }).ToList(),
            Signatory = sig == null ? null : new SignatoryDto
            {
                ReceiverName = sig.Receiver_User != null
                    ? $"{sig.Receiver_User.First_Name} {sig.Receiver_User.Last_Name}".Trim() : null,
                Witness1Name = sig.Witness1_User != null
                    ? $"{sig.Witness1_User.First_Name} {sig.Witness1_User.Last_Name}".Trim() : null
            },

            CollateralType = collateralType,
            Deposits = deposits,
            Machines = machines,
            TotalCollateralAmount = total,
            TotalCollateralAmountText = total.ThaiBahtText()
        };
    }

    public async Task DeleteAsync(int id)
    {
        await _contractRepository.SoftDeleteAsync(id);
    }
}