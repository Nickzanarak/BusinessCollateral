using System;
using System.Collections.Generic;

namespace BusinessCollateral.Api.Domain.Entities;

public partial class Collateral_Deposit
{
    public int Id { get; set; }

    public int Contract_Id { get; set; }

    public int? Deposit_Account_Type_Id { get; set; }

    public string? Account_No { get; set; }

    public string? Account_Name { get; set; }

    public string? Branch_Owner { get; set; }

    public decimal? Collateral_Value { get; set; }

    public string? Collateral_Value_Text { get; set; }

    public decimal? Collateral_Amount { get; set; }

    public string? Collateral_Amount_Text { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Contract Contract { get; set; } = null!;

    public virtual Deposit_Account_Type? Deposit_Account_Type { get; set; }
}
