using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefAccountType
{
    public int AccountTypeId { get; set; }

    public string AccountTypeCode { get; set; } = null!;

    public string? AccountTypeName { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? IsActive { get; set; }
}
