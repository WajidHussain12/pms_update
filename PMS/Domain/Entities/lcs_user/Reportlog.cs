using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class Reportlog
{
    public string? UserId { get; set; }

    public string? UserName { get; set; }

    public string? ReportName { get; set; }

    public DateTime? DownloadTime { get; set; }
}
