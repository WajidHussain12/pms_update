using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefCity
{
    /// <summary>
    /// Auto Generate-PK
    /// </summary>
    public uint CityId { get; set; }

    /// <summary>
    /// 592-KHI/789-LHE etc
    /// </summary>
    public string CityName { get; set; } = null!;

    /// <summary>
    /// 592-KHI/789-LHE etc
    /// </summary>
    public string CityShortName { get; set; } = null!;

    /// <summary>
    /// Express/ OLE/INTL/GIFTWIFTS
    /// </summary>
    public string Province { get; set; } = null!;

    /// <summary>
    /// MTD/MTD-5KG/MTD-10KG/SAME DAY
    /// </summary>
    public string Zone { get; set; } = null!;

    /// <summary>
    /// M-FOR MTDs / S-Same day
    /// </summary>
    public uint? CityIdPbag { get; set; }

    public int? BillingCityId { get; set; }

    public string PTransitType { get; set; } = null!;

    public uint? CityIdMbag { get; set; }

    public string MTransitType { get; set; } = null!;

    public string Barcode { get; set; } = null!;

    public string CityType { get; set; } = null!;

    public DateTime Activity { get; set; }

    /// <summary>
    /// used as city based commission percent
    /// </summary>
    public uint CityIdMix { get; set; }

    public string MMixType { get; set; } = null!;

    /// <summary>
    /// Y/N, ole station check with this table
    /// </summary>
    public string? OleActive { get; set; }

    /// <summary>
    /// OSA/NSA Flag
    /// </summary>
    public string? OsaNsa { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    /// <summary>
    /// CURRENT_TIMESTAMP
    /// </summary>
    public DateTime? DateCreated { get; set; }

    public DateTime? DateModified { get; set; }

    public ulong? IsDelete { get; set; }

    public double Lut { get; set; }

    public string? OleZone { get; set; }

    public string? WsaleZone { get; set; }

    public string? ColorZone { get; set; }
}
