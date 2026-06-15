using System;
using System.Collections.Generic;

namespace BusinessCollateral.Api.Domain.Entities;

public partial class Loan_Account
{
    public int Id { get; set; }

    public int Contract_Id { get; set; }

    public string? Creditor_Name { get; set; }

    public string? Account_No { get; set; }

    public DateOnly? Open_Date { get; set; }

    public decimal? Credit_Limit { get; set; }

    public string? Amount_Text { get; set; }

    public decimal? Interest_Rate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Contract Contract { get; set; } = null!;
}
