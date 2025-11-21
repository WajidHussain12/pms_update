using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserLoginduration
{
    public int LoginDurationId { get; set; }

    public int? Duration { get; set; }

    public ulong? IsActive { get; set; }

    public int? CompanyId { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? UpdationDate { get; set; }
}
