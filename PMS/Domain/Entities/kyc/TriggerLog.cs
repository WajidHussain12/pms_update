using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class TriggerLog
{
    public int Id { get; set; }

    public string? Msg { get; set; }

    public DateTime? Createdon { get; set; }
}
