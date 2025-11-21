using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class Notificationsusersmapping
{
    public int Id { get; set; }

    public int? TypeId { get; set; }

    public int? UserId { get; set; }

    public ulong? IsActive { get; set; }
}
