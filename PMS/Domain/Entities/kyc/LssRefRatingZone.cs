using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefRatingZone
{
    public int RzoneId { get; set; }

    public string? RzoneCode { get; set; }

    public string? RzoneName { get; set; }

    public int? IsDelete { get; set; }

    public string? DivisionCode { get; set; }
}
