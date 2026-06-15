using System;
using System.Collections.Generic;

namespace BusinessCollateral.Api.Domain.Entities;

public partial class Guarantor
{
    public int Id { get; set; }

    public int Contract_Id { get; set; }

    public int Person_Id { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Contract Contract { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
