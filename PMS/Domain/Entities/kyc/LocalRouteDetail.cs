using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LocalRouteDetail
{
    public uint LocalRouteDetailsId { get; set; }

    public uint LocalRouteHeadId { get; set; }

    public uint LocalRouteDetailsCode { get; set; }

    public string? OldRouteCode { get; set; }

    public string LocalRouteDetails { get; set; } = null!;

    public uint HubId { get; set; }

    public uint RouteTypeId { get; set; }

    public string RouteType { get; set; } = null!;

    public string RouteCategory { get; set; } = null!;

    public string? Remarks { get; set; }

    public bool Incentive { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public bool? IsActive { get; set; }

    public uint BranchId { get; set; }

    public uint CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public uint? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
