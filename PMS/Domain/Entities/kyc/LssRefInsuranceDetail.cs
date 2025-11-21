using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefInsuranceDetail
{
    public int Id { get; set; }

    public int? LssRefInsuranceMasterId { get; set; }

    public double? FromAmount { get; set; }

    public double? ToAmount { get; set; }

    public double? Rate { get; set; }

    public string? InsuranceRateType { get; set; }
}
