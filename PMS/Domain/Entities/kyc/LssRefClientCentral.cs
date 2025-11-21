using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefClientCentral
{
    public string ClientId { get; set; } = null!;

    public string CityId { get; set; } = null!;

    public double CentralId { get; set; }

    public DateTime? SystemDateTime { get; set; }
}
