using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_pms;

public partial class PmsTransCalendar
{
    public int Id { get; set; }

    public int? ClientPId { get; set; }

    public string? Day { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public int? ShipmentTypeId { get; set; }

    public int? VehicleTypeId { get; set; }

    public string? LeopardId { get; set; }

    public string? LeopardName { get; set; }
}
