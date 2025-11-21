using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefConsumerIndustryType
{
    public int TypeId { get; set; }

    public string IndustryCode { get; set; } = null!;

    public string IndustryTypename { get; set; } = null!;

    public string? IndustryDefinition { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public bool IsActive { get; set; }
}
