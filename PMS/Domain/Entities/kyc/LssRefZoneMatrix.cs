using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefZoneMatrix
{
    public int Id { get; set; }

    public int? OrgnCityId { get; set; }

    public string? OrgnCityCode { get; set; }

    public int? DstnCityId { get; set; }

    public string? DstnCityCode { get; set; }

    public string? Provience { get; set; }

    public string? Zone { get; set; }

    public string? ZoneName { get; set; }

    public string? Olezone { get; set; }

    public string? Lat { get; set; }

    public string? Long { get; set; }

    public double? Distance { get; set; }

    public string? ProductCode { get; set; }

    public string? ServiceCode { get; set; }

    public string? RatingZone { get; set; }

    public string? RatingZoneProv { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? DateCreated { get; set; }

    public DateTime? DateModified { get; set; }

    public ulong? IsDelete { get; set; }

    public double? Lut { get; set; }
}
