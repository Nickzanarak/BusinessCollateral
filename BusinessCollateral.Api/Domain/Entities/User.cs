using System;
using System.Collections.Generic;

namespace BusinessCollateral.Api.Domain.Entities;

public partial class User
{
    public int Id { get; set; }

    public int? Prefix_Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? First_Name { get; set; }

    public string? Last_Name { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Contract> ContractCreateByNavigations { get; set; } = new List<Contract>();

    public virtual ICollection<Contract> ContractUpdateByNavigations { get; set; } = new List<Contract>();

    public virtual Prefix? Prefix { get; set; }

    public virtual ICollection<Signatory> SignatoryReceiver_Users { get; set; } = new List<Signatory>();

    public virtual ICollection<Signatory> SignatoryWitness1_Users { get; set; } = new List<Signatory>();
}
