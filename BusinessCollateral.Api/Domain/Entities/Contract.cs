using System;
using System.Collections.Generic;

namespace BusinessCollateral.Api.Domain.Entities;

public partial class Contract
{
    public int Id { get; set; }

    public int? Branch_Id { get; set; }

    public string? Location { get; set; }

    public DateOnly? Contract_Date { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual ICollection<Collateral_Deposit> Collateral_Deposits { get; set; } = new List<Collateral_Deposit>();

    public virtual ICollection<Collateral_Machine_Registered> Collateral_Machine_Registereds { get; set; } = new List<Collateral_Machine_Registered>();

    public virtual ICollection<Collateral_Machine_Unregistered> Collateral_Machine_Unregistereds { get; set; } = new List<Collateral_Machine_Unregistered>();

    public virtual User? CreateByNavigation { get; set; }

    public virtual ICollection<Debtor> Debtors { get; set; } = new List<Debtor>();

    public virtual ICollection<Guarantor> Guarantors { get; set; } = new List<Guarantor>();

    public virtual ICollection<Loan_Account> Loan_Accounts { get; set; } = new List<Loan_Account>();

    public virtual ICollection<Signatory> Signatories { get; set; } = new List<Signatory>();

    public virtual User? UpdateByNavigation { get; set; }

    public bool IsDeleted { get; set; }
}
