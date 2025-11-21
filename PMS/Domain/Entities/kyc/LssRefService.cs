using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefService
{
    public int Id { get; set; }

    /// <summary>
    /// Express/ OLE/INTL/GIFTWIFTS
    /// </summary>
    public string? ProductCode { get; set; }

    /// <summary>
    /// OverNight/DTN/
    /// </summary>
    public string? ServiceCode { get; set; }

    public string? ServiceName { get; set; }

    /// <summary>
    /// use will parent calculation like (MOFA/HEC/INS/Health ins/vechiel Ins /NORMAL)
    /// </summary>
    public string? TransactionType { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? DateCreated { get; set; }

    public DateTime? DateModified { get; set; }

    public ulong? IsDelete { get; set; }

    public double? Lut { get; set; }

    public int? SortOrder { get; set; }

    public string? CzProd { get; set; }

    public string? CzServ { get; set; }

    public string? CzTag { get; set; }

    public int? IsKycHide { get; set; }

    public string? Tztype { get; set; }
}
