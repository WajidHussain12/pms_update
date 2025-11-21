using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_pms;

public partial class PmsTransPickup2425April2025
{
    public int Id { get; set; }

    public string CpCell { get; set; } = null!;

    public string? CpName { get; set; }

    public string? CpEmail { get; set; }

    public string? LandMark { get; set; }

    public string? ClientId { get; set; }

    public string? ClientName { get; set; }

    public DateOnly? PickupDate { get; set; }

    public int? PickupTypeId { get; set; }

    public string? RouteCode { get; set; }

    public string? CourierId { get; set; }

    public string? CourierName { get; set; }

    public string? Address { get; set; }

    public int? ShipmentCategoryId { get; set; }

    public int? Pieces { get; set; }

    public decimal? Weight { get; set; }

    public int? ReqCityId { get; set; }

    public int? PickCityId { get; set; }

    public int? DstnCityId { get; set; }

    public int? CurrentStatus { get; set; }

    public string? CurrentRemarks { get; set; }

    public int? CalendarId { get; set; }

    public int? SourceId { get; set; }

    public int? VehicleTypeId { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public ulong? IsActive { get; set; }

    public ulong? IsCompleted { get; set; }

    public ulong? IsSmsSent { get; set; }

    public int? ReasonId { get; set; }

    public string? ALatitude { get; set; }

    public string? ALongitude { get; set; }

    public string? PLatitude { get; set; }

    public string? PLongitude { get; set; }

    public DateOnly? PickedDate { get; set; }

    public TimeOnly? PickedTime { get; set; }

    public DateOnly? AcceptDate { get; set; }

    public TimeOnly? AcceptTime { get; set; }

    public int? LocationId { get; set; }
}
