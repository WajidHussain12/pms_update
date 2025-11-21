using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserScreen
{
    public int ScreenId { get; set; }

    public string? Name { get; set; }

    public string? IconPath { get; set; }

    public string? ShortName { get; set; }

    public int? SubModuleId { get; set; }

    public string? Area { get; set; }

    public string? Controller { get; set; }

    public string? Action { get; set; }

    public string? Parameters { get; set; }

    public ulong? IsActive { get; set; }

    public int? CompanyId { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? UpdationDate { get; set; }

    public string? FullUrl { get; set; }

    public int? CountryId { get; set; }

    public int? ModuleId { get; set; }

    public int? SortOrder { get; set; }

    public int? OldId { get; set; }

    public double? Lut { get; set; }

    public int? DisplayCode { get; set; }
}
