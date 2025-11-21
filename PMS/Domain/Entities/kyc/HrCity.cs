using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class HrCity
{
    public string Code { get; set; } = null!;

    public string ProvCode { get; set; } = null!;

    public string CountryCode { get; set; } = null!;

    public string RzoneCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string ShortName { get; set; } = null!;

    public string StationId { get; set; } = null!;

    public int? BranchLocation { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public string UpdatedBy { get; set; } = null!;

    public DateTime UpdatedDate { get; set; }
}
