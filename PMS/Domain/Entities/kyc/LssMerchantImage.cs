using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssMerchantImage
{
    public int ImageId { get; set; }

    public string? ClientId { get; set; }

    public DateTime? DateTime { get; set; }

    public string? ImagePath { get; set; }

    public string? ActivityMessage { get; set; }

    public sbyte? IsImage { get; set; }
}
