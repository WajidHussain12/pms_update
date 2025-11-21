using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserLocationmapping
{
    public int UserLocationMappingId { get; set; }

    public int? UserId { get; set; }

    public int? LocationId { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? UpdationDate { get; set; }

    public ulong? IsActive { get; set; }

    public double? Lut { get; set; }
}
