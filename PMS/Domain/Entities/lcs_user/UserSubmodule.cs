using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserSubmodule
{
    public int SubModuleId { get; set; }

    public string? Name { get; set; }

    public string? IconPath { get; set; }

    public string? ShortName { get; set; }

    public int? ModuleId { get; set; }

    public ulong? IsActive { get; set; }

    public int? CompanyId { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? UpdationDate { get; set; }

    public int? CountryId { get; set; }

    public int? SortOrder { get; set; }

    public string? Type { get; set; }

    public int? OldId { get; set; }

    public double? Lut { get; set; }
}
