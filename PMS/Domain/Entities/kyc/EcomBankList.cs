using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

/// <summary>
/// Banks list added by admin
/// </summary>
public partial class EcomBankList
{
    public int Id { get; set; }

    public int? AdminUserId { get; set; }

    public uint? BankTypeId { get; set; }

    public string? BankName { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool? IsDeleted { get; set; }
}
