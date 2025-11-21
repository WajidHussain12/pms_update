using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefFuelChargesEcomCopy
{
    public int FuelChargesId { get; set; }

    public string ClientId { get; set; } = null!;

    public string CityId { get; set; } = null!;

    public DateOnly EffectiveDateFrom { get; set; }

    public DateOnly? EffectiveDateTo { get; set; }

    public int? FuelType { get; set; }

    public decimal? Fuelprice { get; set; }

    public decimal? Baseprice { get; set; }

    public double? Lut { get; set; }

    public DateTime Activity { get; set; }

    public int? IsDelete { get; set; }

    public int? CorporateTariffId { get; set; }

    public int? IsPush { get; set; }
}
