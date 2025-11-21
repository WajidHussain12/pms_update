using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefRateMatrixCorporate
{
    /// <summary>
    /// Auto Generate-PK
    /// </summary>
    public int Id { get; set; }

    public string? ClientId { get; set; }

    public string? OrgnCityId { get; set; }

    /// <summary>
    /// LEOPARDS EXPRESS
    /// </summary>
    public string? DivisionCode { get; set; }

    /// <summary>
    /// Express/ OLE/INTL/GIFTWIFTS
    /// </summary>
    public string? ProductCode { get; set; }

    /// <summary>
    /// OverNight/DTN/
    /// </summary>
    public string? ServiceCode { get; set; }

    /// <summary>
    /// overnight/MTD-5KG/YELLOWBOX-5
    /// </summary>
    public string? ServiceCategoryCode { get; set; }

    public string? PaymentType { get; set; }

    public string? ZoneName { get; set; }

    /// <summary>
    /// CityID for Zone Name
    /// </summary>
    public int? ZoneCityId { get; set; }

    /// <summary>
    /// W/S/D or any other can add
    /// </summary>
    public string? RatingZone { get; set; }

    /// <summary>
    /// Gram/KG/
    /// </summary>
    public string? WeightType { get; set; }

    /// <summary>
    /// 1
    /// </summary>
    public double? FromWeight { get; set; }

    /// <summary>
    /// 500
    /// </summary>
    public double? ToWeight { get; set; }

    /// <summary>
    /// 50
    /// </summary>
    public double? TarrifRate { get; set; }

    /// <summary>
    /// 500
    /// </summary>
    public double? AddWeight { get; set; }

    /// <summary>
    /// 30
    /// </summary>
    public double? AddCharges { get; set; }

    public double? ReturnRate { get; set; }

    /// <summary>
    /// Optional
    /// </summary>
    public double? OtherCharges { get; set; }

    /// <summary>
    /// Weight/item/pieces
    /// </summary>
    public string? CalculationType { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? DateCreated { get; set; }

    public DateTime? DateModified { get; set; }

    public ulong? IsDelete { get; set; }

    public double? Lut { get; set; }

    public string? Currency { get; set; }

    public string? Tag { get; set; }

    public int? ShipmentCodeId { get; set; }

    public float? StandardTerrif { get; set; }

    public float? StandardAddTerrif { get; set; }

    public float? BaseLineTerrif { get; set; }

    public float? BaseLineAddTerrif { get; set; }

    public float? ActualTerrif { get; set; }

    public float? ActualAddTerrif { get; set; }

    /// <summary>
    /// Discounted/Customized
    /// </summary>
    public string? RateType { get; set; }

    /// <summary>
    /// 10% or 60
    /// </summary>
    public float? RateTypeValue { get; set; }

    public DateOnly? EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }

    public string? TerrifType { get; set; }

    public int? ZoneTypeId { get; set; }

    public string? ZoneTypeName { get; set; }

    public ulong? WithGst { get; set; }

    public DateTime? SystemDateTime { get; set; }

    public string? TariffYear { get; set; }

    public string? ReturnChargesType { get; set; }

    public double? ReturnCharges { get; set; }

    public DateOnly? ApplicableDate { get; set; }

    public ulong? IsUpdate { get; set; }

    public long? EcommId { get; set; }

    public int? CorporateTariffId { get; set; }

    public int? Updatedon { get; set; }

    public int? TariffId { get; set; }
}
