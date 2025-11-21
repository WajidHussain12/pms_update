using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefClientValidation
{
    public int Id { get; set; }

    public string? Cnic { get; set; }

    public string? BankAcNo { get; set; }

    public string? CellNo { get; set; }

    public string? IbanNo { get; set; }

    public string? ClientId { get; set; }

    public string? Ntn { get; set; }

    public string? Email { get; set; }

    public DateTime? CreatedDate { get; set; }
}
