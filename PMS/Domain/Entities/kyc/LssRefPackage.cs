using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefPackage
{
    public int PackageId { get; set; }

    public string PackageCode { get; set; } = null!;

    public string? PackageName { get; set; }

    public int? PackageLength { get; set; }

    public int? PackageWidth { get; set; }

    public int? PackageHeight { get; set; }

    public float? PackageVolWeight { get; set; }

    public float? PackageScaleWeight { get; set; }

    public DateTime? CreateOn { get; set; }

    public int? CreateBy { get; set; }

    public DateTime? UpdateOn { get; set; }

    public int? UpdateBy { get; set; }

    public string? Status { get; set; }

    public DateTime? SystemDateTime { get; set; }
}
