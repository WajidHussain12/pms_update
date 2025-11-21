using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_pms;

public partial class PmsSla
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? BillingType { get; set; }

    public ulong? IsActive { get; set; }
}
