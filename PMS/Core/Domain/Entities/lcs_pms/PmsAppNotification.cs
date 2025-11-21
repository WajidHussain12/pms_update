using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_pms;

public partial class PmsAppNotification
{
    public int NotId { get; set; }

    public int? AppId { get; set; }

    public int? ScreenId { get; set; }

    public int? PickupId { get; set; }

    public string? Title { get; set; }

    public string? ClientId { get; set; }

    public string? ClientName { get; set; }

    public string? Message { get; set; }

    public string? EmpNo { get; set; }
}
