using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class HrRbiIncentiveDetail
{
    public string? StationId { get; set; }

    public string? CourId { get; set; }

    public string? CourName { get; set; }

    public string? ShimpmentType { get; set; }

    public string? WeightSlab { get; set; }

    public string? CnNumber { get; set; }

    public int? ShipmentTypeId { get; set; }

    public string? ClientId { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? TotalWeight { get; set; }

    public int? RateId { get; set; }

    public decimal? OldIncentive { get; set; }

    public decimal? NewIncentive { get; set; }

    public decimal? FinalIncentive { get; set; }

    public int? CreateBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? Year { get; set; }

    public int? Month { get; set; }
}
