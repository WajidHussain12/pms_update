using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefClientCentralName
{
    public uint CentralId { get; set; }

    public string CentralName { get; set; } = null!;

    public DateTime? SystemDateTime { get; set; }
}
