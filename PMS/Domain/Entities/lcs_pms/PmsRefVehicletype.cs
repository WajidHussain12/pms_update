using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_pms;

public partial class PmsRefVehicletype
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public ulong? IsAvailable { get; set; }
}
