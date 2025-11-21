using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserUserright
{
    public int UserRightId { get; set; }

    public int UserId { get; set; }

    public int ScreenId { get; set; }

    public ulong Add { get; set; }

    public ulong Edit { get; set; }

    public ulong Delete { get; set; }

    public ulong View { get; set; }

    public ulong Reverse { get; set; }

    public ulong IsActive { get; set; }

    public int? CompanyId { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? UpdationDate { get; set; }

    public double? Lut { get; set; }
}
