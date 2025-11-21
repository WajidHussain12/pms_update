using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class EcomCityArea
{
    public int Id { get; set; }

    public int? CityId { get; set; }

    public string? AreaTitle { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool? IsDeleted { get; set; }

    public bool? IsOther { get; set; }

    public virtual ICollection<EcomCitySubarea> EcomCitySubareas { get; set; } = new List<EcomCitySubarea>();
}
