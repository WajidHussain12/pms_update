using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefDivision
{
    public int Id { get; set; }

    /// <summary>
    /// Express / GiftWifts/Intl
    /// </summary>
    public string? DivisionCode { get; set; }

    public string? DivisionName { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? DateCreated { get; set; }

    public DateTime? DateModified { get; set; }

    public ulong? IsDelete { get; set; }

    public double? Lut { get; set; }

    public int? SortOrder { get; set; }

    public DateTime? SystemDateTime { get; set; }
}
