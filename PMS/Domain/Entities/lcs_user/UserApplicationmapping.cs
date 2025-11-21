using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserApplicationmapping
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ApplicationId { get; set; }

    public ulong IsLogin { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreationDate { get; set; }

    public ulong IsActive { get; set; }
}
