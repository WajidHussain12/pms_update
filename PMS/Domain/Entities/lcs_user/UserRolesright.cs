using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

/// <summary>
/// 			
/// </summary>
public partial class UserRolesright
{
    public int RoleRightId { get; set; }

    public int? RoleId { get; set; }

    public int? ScreenId { get; set; }

    public ulong? IsAdd { get; set; }

    public ulong? IsEdit { get; set; }

    public ulong? IsDelete { get; set; }

    public ulong? IsView { get; set; }

    public ulong IsReverse { get; set; }

    public ulong? IsActive { get; set; }

    public int? CountryId { get; set; }

    public int? CompanyId { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? UpdationDate { get; set; }

    public double? Lut { get; set; }

    public int? OldId { get; set; }
}
