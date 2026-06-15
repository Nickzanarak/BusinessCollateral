using System;
using System.Collections.Generic;

namespace BusinessCollateral.Api.Domain.Entities;

public partial class Signatory
{
    public int Id { get; set; }

    public int Contract_Id { get; set; }

    public int? Receiver_User_Id { get; set; }

    public int? Witness1_User_Id { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Contract Contract { get; set; } = null!;

    public virtual User? Receiver_User { get; set; }

    public virtual User? Witness1_User { get; set; }
}
