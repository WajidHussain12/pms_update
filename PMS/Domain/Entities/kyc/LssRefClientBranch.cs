using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefClientBranch
{
    public int BranchId { get; set; }

    public string ClientId { get; set; } = null!;

    public string CityId { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public string? BranchName { get; set; }

    public string? BranchAddress { get; set; }

    public DateTime? SystemDateTime { get; set; }
}
