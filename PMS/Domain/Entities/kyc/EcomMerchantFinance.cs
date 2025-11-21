using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

/// <summary>
/// Client or merchant finance details data
/// </summary>
public partial class EcomMerchantFinance
{
    public uint Id { get; set; }

    public int? MerchantId { get; set; }

    public int? BankId { get; set; }

    public string? BankBranch { get; set; }

    public string? BankAcTitle { get; set; }

    public string? BankAcNo { get; set; }

    public string? IbanNo { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool? IsDeleted { get; set; }

    public string? CityId { get; set; }

    public int? IsPush { get; set; }
}
