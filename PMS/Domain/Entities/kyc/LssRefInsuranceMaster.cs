using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefInsuranceMaster
{
    public int Id { get; set; }

    public string? ClientId { get; set; }

    public sbyte? InsuranceEnable { get; set; }

    public string? InsuranceType { get; set; }

    public string? InsuranceAboveType { get; set; }

    public double? InsuranceAboveRate { get; set; }

    public DateOnly? ApplicableDate { get; set; }

    public string? CityId { get; set; }
}
