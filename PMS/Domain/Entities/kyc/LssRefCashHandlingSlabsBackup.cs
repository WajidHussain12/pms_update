using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefCashHandlingSlabsBackup
{
    public int HandlingId { get; set; }

    public string? DivisionCode { get; set; }

    public string? ProductCode { get; set; }

    public string? ServiceCode { get; set; }

    public float? FromAmount { get; set; }

    public float? ToAmount { get; set; }

    /// <summary>
    /// Fixed / Percentage
    /// </summary>
    public string? RateType { get; set; }

    public float? Rate { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public string? ServiceCategoryCode { get; set; }

    public string? ChargesType { get; set; }

    public float? ChargesAmount { get; set; }

    public string? ClientId { get; set; }
}
