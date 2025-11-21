using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserRole
{
    public int RoleId { get; set; }

    public string? Name { get; set; }

    public ulong? IsActive { get; set; }

    public int? CountryId { get; set; }

    public int? CompanyId { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? UpdationDate { get; set; }

    public ulong? IsNavigator { get; set; }

    public int? OldId { get; set; }
}
