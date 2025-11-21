using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class UserApiusermapping
{
    public int Id { get; set; }

    public int ApiUserId { get; set; }

    public int ApiId { get; set; }

    public DateTime CreationDate { get; set; }
}
