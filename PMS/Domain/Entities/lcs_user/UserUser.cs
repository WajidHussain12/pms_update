using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserUser
{
    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Password { get; set; }

    public int UserTypeId { get; set; }

    public string? MacAddress { get; set; }

    public ulong IsLogin { get; set; }

    public DateTime ExpiryDate { get; set; }

    public string? Token { get; set; }

    public int RoleId { get; set; }

    public string? PhoneNo { get; set; }

    public int? RelationalId { get; set; }

    public int CompanyId { get; set; }

    public int? ApplicationId { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? UpdationDate { get; set; }

    public ulong IsActive { get; set; }

    public DateTime? LoginDate { get; set; }

    public ulong? IsLocked { get; set; }

    public int LogPeriod { get; set; }

    public int CountryId { get; set; }

    public int CityId { get; set; }

    public string? CityIdsString { get; set; }

    public int? DefaultLocationId { get; set; }

    public string? LocationIdsString { get; set; }

    public string? ModuleIdsString { get; set; }

    public string? SubModuleIdsString { get; set; }

    public int? ZoneId { get; set; }

    public string? ProfilePicture { get; set; }

    public string? ReportsIdsString { get; set; }

    public int? CnuserTypeId { get; set; }

    public ulong? IsManager { get; set; }

    public ulong IsZonalAccountant { get; set; }

    public ulong? BlockWidget { get; set; }

    public ulong? WidgetLogin { get; set; }

    public string? ApplicationIdsString { get; set; }

    public int? ParentId { get; set; }

    public ulong? IsAdvertisment { get; set; }

    public double? Lut { get; set; }

    public ulong Tfa { get; set; }

    public int? Tfacode { get; set; }
}
