using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefContactsType
{
    public int PocTypeId { get; set; }

    public string PocCategory { get; set; } = null!;

    public string PocType { get; set; } = null!;

    public int? Status { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? CreatedBy { get; set; }
}
