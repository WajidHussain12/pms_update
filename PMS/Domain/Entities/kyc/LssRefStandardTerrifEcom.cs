using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefStandardTerrifEcom
{
    public int StId { get; set; }

    public string DivisionCode { get; set; } = null!;

    public string ProductCode { get; set; } = null!;

    public string ServiceCode { get; set; } = null!;

    public string ServiceCategoryCode { get; set; } = null!;

    public string Zone { get; set; } = null!;

    public float FromWeight { get; set; }

    public float ToWeight { get; set; }

    public float AddWeight { get; set; }

    public float? StandardTerrif { get; set; }

    public float? StandardAddTerrif { get; set; }

    public float? BaseLineTerrif { get; set; }

    public float? BaseLineAddTerrif { get; set; }

    public float? ActualTerrif { get; set; }

    public float? ActualAddTerrif { get; set; }

    public int? Status { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public string ZoneTypeName { get; set; } = null!;

    public string? TariffYear { get; set; }
}
