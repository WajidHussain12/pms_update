using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserApiuser
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string ApiKey { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? UpdationDate { get; set; }

    public int? UpdatedBy { get; set; }

    public ulong IsActive { get; set; }
}
