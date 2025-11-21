using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_pms;

public partial class PmsRefSource
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Link { get; set; }

    public ulong? IsActive { get; set; }
}
