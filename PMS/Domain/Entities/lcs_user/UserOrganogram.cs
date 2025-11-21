using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserOrganogram
{
    public int OrganogramId { get; set; }

    public int? ParentId { get; set; }

    public int? UserId { get; set; }

    public int? DepartmentId { get; set; }

    public ulong? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? UpdationDate { get; set; }
}
