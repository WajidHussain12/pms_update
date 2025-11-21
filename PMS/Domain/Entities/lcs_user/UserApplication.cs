using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserApplication
{
    public int ApplicationId { get; set; }

    public string? Name { get; set; }

    public ulong? IsActive { get; set; }

    public int? ApplicationModeId { get; set; }

    public int? CompanyId { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? UpdationDate { get; set; }

    public ulong IsSmsAllow { get; set; }
}
