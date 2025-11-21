using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefConsumerType
{
    public int CTypeId { get; set; }

    public string CTypeCode { get; set; } = null!;

    public string? CTypeName { get; set; }

    public DateTime? CCreatedOn { get; set; }

    public int? CCreatedBy { get; set; }

    public int? IsActive { get; set; }
}
