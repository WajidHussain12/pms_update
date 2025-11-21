using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefConsumerSegment
{
    public int SegmentId { get; set; }

    public string SegmentCode { get; set; } = null!;

    public string? SegmentName { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? CreateBy { get; set; }

    public int? IsActive { get; set; }

    public string? IndustryCode { get; set; }
}
