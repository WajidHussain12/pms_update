using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_pms;

public partial class PmsRefReason
{
    public int Id { get; set; }

    public int? StatusId { get; set; }

    public string? Desc { get; set; }

    public ulong? IsActive { get; set; }
}
