using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefServicesCategory
{
    public int Id { get; set; }

    public string? ServiceCode { get; set; }

    public string? ServiceCategoryCode { get; set; }

    public string? ServiceCategoryName { get; set; }

    public string? RateCalculation { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? DateCreated { get; set; }

    public DateTime? DateModified { get; set; }

    public ulong? IsDelete { get; set; }

    public double? Lut { get; set; }

    public int? SortOrder { get; set; }

    public int? IsKycHide { get; set; }
}
