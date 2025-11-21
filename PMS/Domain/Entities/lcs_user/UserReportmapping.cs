using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserReportmapping
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ReportId { get; set; }

    public ulong? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdationDate { get; set; }

    public double? Lut { get; set; }
}
