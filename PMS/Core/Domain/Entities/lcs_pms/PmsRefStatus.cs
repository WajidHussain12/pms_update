using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_pms;

public partial class PmsRefStatus
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Colour { get; set; }

    public ulong? IsActive { get; set; }

    public int? SortingOrder { get; set; }
}
