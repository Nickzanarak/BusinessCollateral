using System;
using System.Collections.Generic;

namespace BusinessCollateral.Api.Domain.Entities;

public partial class Deposit_Account_Type
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Collateral_Deposit> Collateral_Deposits { get; set; } = new List<Collateral_Deposit>();
}
