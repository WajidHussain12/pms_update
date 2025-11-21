using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class Reportapiuser
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string? Password { get; set; }

    public string? Company { get; set; }

    public string? Department { get; set; }

    public string? HashKey { get; set; }

    public string? ActiveToken { get; set; }

    public string? CityId { get; set; }

    public string? Zone { get; set; }
}
