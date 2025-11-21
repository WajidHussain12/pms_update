using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_pms;

public partial class PmsRefSla
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? TimeDiff { get; set; }

    public ulong? IsDeleted { get; set; }

    public int? SortId { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }
}
