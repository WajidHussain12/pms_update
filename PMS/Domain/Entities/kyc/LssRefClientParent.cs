using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefClientParent
{
    public int ParentId { get; set; }

    public string ParentCode { get; set; } = null!;

    public string? ParentName { get; set; }

    public DateTime? SystemDateTime { get; set; }
}
