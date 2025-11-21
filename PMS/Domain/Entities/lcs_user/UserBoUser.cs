using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserBoUser
{
    public int Id { get; set; }

    public int Userid { get; set; }

    /// <summary>
    /// 780
    /// </summary>
    public int? CentralBoId { get; set; }

    public ulong? IsActive { get; set; }

    public string? BoNature { get; set; }
}
