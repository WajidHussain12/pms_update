using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LocalSalesTerritoryDetail
{
    public int LocalSalesTerritoryDetailsId { get; set; }

    public string? LocalSalesTerritoryDetailsCode { get; set; }

    public string? LocalSalesTerritoryDetailsName { get; set; }

    public string? LocalSalesTerritoryHeadCode { get; set; }

    public int? RouteTypeId { get; set; }

    public string? RouteTypeName { get; set; }

    public string? RouteCategory { get; set; }

    public bool? Incentive { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public ulong? IsActive { get; set; }

    public int? BranchId { get; set; }

    /// <summary>
    /// for Creator User Id
    /// </summary>
    public int? CreatedBy { get; set; }

    /// <summary>
    /// for Created Datetime
    /// </summary>
    public DateTime? CreatedOnUtc { get; set; }

    /// <summary>
    /// for Updater User Id
    /// </summary>
    public int? UpdatedBy { get; set; }

    /// <summary>
    /// for Updated Datetime
    /// </summary>
    public DateTime? UpdatedOnUtc { get; set; }
}
