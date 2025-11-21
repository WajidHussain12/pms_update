using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.lcs_user;

public partial class Userloginlog
{
    public int Id { get; set; }

    public int TfacodeId { get; set; }

    public DateTime CreationDate { get; set; }
}
