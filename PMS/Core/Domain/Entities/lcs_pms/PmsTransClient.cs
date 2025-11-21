using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_pms;

public partial class PmsTransClient
{
    public int ClientPId { get; set; }

    public string ClntId { get; set; } = null!;

    public string? ClntName { get; set; }

    public string? BillingType { get; set; }

    public string? ClntBranch { get; set; }

    public DateOnly? AcntOpenDate { get; set; }

    public string? Address { get; set; }

    public string? Address2 { get; set; }

    public string? LandMark { get; set; }

    public string? ContPerson1 { get; set; }

    public string? ClntStatusCode { get; set; }

    public string CityId { get; set; } = null!;

    public string? RecoveryCity { get; set; }

    public string? Email { get; set; }

    public string? Cell1 { get; set; }

    public string? RouteCode { get; set; }

    public string? CourId { get; set; }

    public string? SaleId { get; set; }

    public int? PdShipment { get; set; }

    public decimal? PdWeight { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public double Lut { get; set; }

    public ulong? IsScheduleActive { get; set; }
}
