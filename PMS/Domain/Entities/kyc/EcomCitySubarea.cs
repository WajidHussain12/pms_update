using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class EcomCitySubarea
{
    public int Id { get; set; }

    public int? AreaId { get; set; }

    public string? SubareaTitle { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool? IsDeleted { get; set; }

    public bool? IsOther { get; set; }

    public virtual EcomCityArea? Area { get; set; }
}
