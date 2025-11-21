using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class OmsLeopardsCity
{
    public uint CityId { get; set; }

    public string CityName { get; set; } = null!;

    public string CityShortName { get; set; } = null!;

    public string Province { get; set; } = null!;

    public string Zone { get; set; } = null!;

    public uint? CityIdPbag { get; set; }

    public string PTransitType { get; set; } = null!;

    public uint? CityIdMbag { get; set; }

    public string? MTransitType { get; set; }

    public string? Barcode { get; set; }

    public string CityType { get; set; } = null!;

    public DateTime Activity { get; set; }

    public uint CityIdMix { get; set; }

    public string? MMixType { get; set; }

    public double Lut { get; set; }

    public bool IsDeleted { get; set; }
}
