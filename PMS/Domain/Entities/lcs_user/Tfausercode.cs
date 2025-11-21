using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class Tfausercode
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public int Code { get; set; }

    public DateTime CreationDate { get; set; }

    public string? EmpNo { get; set; }

    public ulong? IsAuthenticate { get; set; }
}
