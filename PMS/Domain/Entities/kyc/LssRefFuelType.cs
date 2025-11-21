using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefFuelType
{
    public uint Fueltype { get; set; }

    public string Desc { get; set; } = null!;

    public decimal Fuelfactor { get; set; }

    public DateTime? SystemDateTime { get; set; }
}
