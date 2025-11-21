using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_pms;

public partial class PmsRefPickuptype
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public ulong? IsActive { get; set; }
}
