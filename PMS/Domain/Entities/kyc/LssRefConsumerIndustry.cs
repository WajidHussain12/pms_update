using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefConsumerIndustry
{
    public int IndustryId { get; set; }

    public string IndustryCode { get; set; } = null!;

    public string? SegmentCode { get; set; }

    public string? SegmentName { get; set; }

    public string? IndustryName { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? CreatedBy { get; set; }

    public int? IsActive { get; set; }
}
