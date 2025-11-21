using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class KycActivityLog
{
    public int LogId { get; set; }

    public int? UserId { get; set; }

    public string? UserName { get; set; }

    public DateTime? DateTime { get; set; }

    public string? ActivityMessage { get; set; }

    public string? ClientId { get; set; }

    public int? TariffId { get; set; }

    public string? Description { get; set; }
}
