using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefProductDetail
{
    public int Id { get; set; }

    public string? MasterProduct { get; set; }

    public string? ProductCode { get; set; }

    public string? ProductName { get; set; }

    public string? ProvinceCode { get; set; }

    public double? GstPer { get; set; }

    public string? GstFlag { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? DateCreated { get; set; }

    public DateTime? DateModified { get; set; }

    public ulong? IsDelete { get; set; }

    public double? Lut { get; set; }

    public int? SortOrder { get; set; }
}
