using System;
using System.Collections.Generic;

namespace BusinessCollateral.Api.Domain.Entities;

public partial class Person
{
    public int Id { get; set; }

    public int? Person_Type_Id { get; set; }

    public int? Prefix_Id { get; set; }

    public string? First_Name { get; set; }

    public string? Last_Name { get; set; }

    public string? Id_Card_No { get; set; }

    public string? Group_Code { get; set; }

    public string? Cif { get; set; }

    public string? Address_No { get; set; }

    public string? Moo { get; set; }

    public string? Building { get; set; }

    public string? Room_No { get; set; }

    public string? Floor { get; set; }

    public string? Village { get; set; }

    public string? Alley { get; set; }

    public string? Road { get; set; }

    public string? Province { get; set; }

    public string? District { get; set; }

    public string? Sub_District { get; set; }

    public string? Postal_Code { get; set; }

    public string? Phone { get; set; }

    public string? Nationality { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Debtor> Debtors { get; set; } = new List<Debtor>();

    public virtual ICollection<Guarantor> Guarantors { get; set; } = new List<Guarantor>();

    public virtual Person_Type? Person_Type { get; set; }

    public virtual Prefix? Prefix { get; set; }
}
