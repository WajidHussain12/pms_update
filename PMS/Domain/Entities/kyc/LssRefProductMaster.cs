using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefProductMaster
{
    public int Id { get; set; }

    /// <summary>
    /// Express / GiftWifts/Intl 
    /// FK-  (lss.ref_division
    /// </summary>
    public string? DivisionCode { get; set; }

    /// <summary>
    /// Express/ OLE/INTL/GIFTWIFTS
    /// </summary>
    public string? ProductMaster { get; set; }

    public string? ProductName { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? DateCreated { get; set; }

    public DateTime? DateModified { get; set; }

    public ulong? IsDelete { get; set; }

    public double? Lut { get; set; }

    public int? SortOrder { get; set; }
}
