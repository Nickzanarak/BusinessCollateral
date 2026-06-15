using System;
using System.Collections.Generic;

namespace BusinessCollateral.Api.Domain.Entities;

public partial class Collateral_Machine_Registered
{
    public int Id { get; set; }

    public int Contract_Id { get; set; }

    public string? Machine_List { get; set; }

    public string? Machine_Type { get; set; }

    public string? Machine_Name { get; set; }

    public string? Reg_No { get; set; }

    public string? Brand { get; set; }

    public string? Model { get; set; }

    public int? Year { get; set; }

    public string? Serial_No { get; set; }

    public int? Quantity { get; set; }

    public decimal? Collateral_Value { get; set; }

    public string? Collateral_Value_Text { get; set; }

    public decimal? Collateral_Amount { get; set; }

    public string? Collateral_Amount_Text { get; set; }

    public string? Issuing_Agency { get; set; }

    public string? Reg_Type { get; set; }

    public string? Floor { get; set; }

    public string? Village { get; set; }

    public string? Alley { get; set; }

    public string? Road { get; set; }

    public string? Province { get; set; }

    public string? District { get; set; }

    public string? Sub_District { get; set; }

    public string? Postal_Code { get; set; }
    public string? Location_No { get; set; }

    public string? Doc_No { get; set; }

    public DateOnly? Reg_Date { get; set; }

    public string? Production_Country { get; set; }

    public int? Purchase_Year { get; set; }

    public string? Asset_Group { get; set; }

    public DateOnly? Start_Date { get; set; }

    public decimal? Purchase_Price { get; set; }

    public string? Usage_Status { get; set; }

    public string? Remark { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Contract Contract { get; set; } = null!;
}
