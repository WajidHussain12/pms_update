using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LocalSalesTerritoryHead
{
    public int LocalSalesTerritoryHeadId { get; set; }

    public string? LocalSalesTerritoryHeadCode { get; set; }

    public string? LocalSalesTerritoryHeadName { get; set; }

    public string? Division { get; set; }

    public int? ChiefEmpNo { get; set; }

    public string? ChiefName { get; set; }

    public int? BranchId { get; set; }

    public int? HubId { get; set; }

    public ulong? IsActive { get; set; }

    /// <summary>
    /// For Creator User Id
    /// </summary>
    public int? CreatedBy { get; set; }

    /// <summary>
    /// For Created Datetime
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

    public double? Lut { get; set; }
}
