using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class Client
{
    public string ClntId { get; set; } = null!;

    public string? ClntName { get; set; }

    public string? ClntBranch { get; set; }

    public DateOnly? AcntOpenDate { get; set; }

    public byte? RefByComm { get; set; }

    public byte? RecByComm { get; set; }

    public byte? SalByComm { get; set; }

    public string? Address { get; set; }

    public string? ContPerson1 { get; set; }

    public string? ContPerson2 { get; set; }

    public string? ContPerson3 { get; set; }

    public string? GstNo { get; set; }

    public string? NtnNo { get; set; }

    public string CnicNo { get; set; } = null!;

    public string TaxCategory { get; set; } = null!;

    public byte? Gst { get; set; }

    public string? ClntStatusCode { get; set; }

    public DateOnly? AcntCloseDate { get; set; }

    public string CityId { get; set; } = null!;

    public string? RecoveryCity { get; set; }

    public string? Email { get; set; }

    public byte? Discount { get; set; }

    public byte? Registered { get; set; }

    public string? Cell1 { get; set; }

    public string? Cell2 { get; set; }

    public string? Cell3 { get; set; }

    public string? FaxNo { get; set; }

    public string? CourId { get; set; }

    public string? RefId { get; set; }

    public string? RecoverId { get; set; }

    public string? SaleId { get; set; }

    public string? Cp1Designation { get; set; }

    public string? Cp2Designation { get; set; }

    public string? Cp3Designation { get; set; }

    public decimal? HandlingCharges { get; set; }

    public byte? Logistic { get; set; }

    public sbyte? HalfMonthBilling { get; set; }

    public bool? FuelFactor { get; set; }

    public bool? Insurance { get; set; }

    public uint MinimumBilling { get; set; }

    public string? UserId { get; set; }

    public DateOnly? AccTransferDate { get; set; }

    public DateTime Activity { get; set; }

    public double Lut { get; set; }
}
