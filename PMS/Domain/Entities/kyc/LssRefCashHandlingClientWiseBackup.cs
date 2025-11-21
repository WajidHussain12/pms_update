using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefCashHandlingClientWiseBackup
{
    public int HandlingDetailId { get; set; }

    /// <summary>
    /// FK-lss_ref_cash_handling_slabs
    /// </summary>
    public int? HandlingId { get; set; }

    public string LcsClientId { get; set; } = null!;

    public int? CompanyId { get; set; }

    public DateOnly? ApplicableDate { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public string? CityId { get; set; }

    public int? CorporateTariffId { get; set; }

    public string? AboveChargesType { get; set; }

    public float? AboveChargesRate { get; set; }
}
