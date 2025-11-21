using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssRefClientCopy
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

    public string? TaxCategory { get; set; }

    public float? Gst { get; set; }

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

    public uint? HandlingCharges { get; set; }

    public byte? Logistic { get; set; }

    public sbyte? HalfMonthBilling { get; set; }

    public bool? FuelFactor { get; set; }

    public bool? Insurance { get; set; }

    public uint MinimumBilling { get; set; }

    public string? UserId { get; set; }

    public DateOnly? AccTransferDate { get; set; }

    /// <summary>
    /// CURRENT_TIMESTAMP
    /// </summary>
    public DateTime? Activity { get; set; }

    public double Lut { get; set; }

    public int? ParentId { get; set; }

    public string? ParentCode { get; set; }

    public string? ParentName { get; set; }

    public string? ClientType { get; set; }

    public string? ClientSegment { get; set; }

    public string? ClientIndustry { get; set; }

    public string? RegisteredAddress { get; set; }

    public string? BusinessAddress { get; set; }

    public string? ShippingAddress { get; set; }

    public int? IsCentralized { get; set; }

    public string? CentralizedClient { get; set; }

    public int? IsNationwide { get; set; }

    public int? IsCod { get; set; }

    public int? IsActive { get; set; }

    public string? AccoutType { get; set; }

    public DateTime? AccountOpenDate { get; set; }

    public DateTime? AccountClosingDate { get; set; }

    public DateTime? NgoExpiryDate { get; set; }

    public DateTime? AgreementEndDate { get; set; }

    public float? CreditLimit { get; set; }

    public int? CreditPeriod { get; set; }

    public float? MinBillingAmount { get; set; }

    public int? Createdby { get; set; }

    public int? Updatedby { get; set; }

    public int? Createdon { get; set; }

    public int? Updatedon { get; set; }

    public int? IsBranchDetail { get; set; }

    public int? IsPieceRate { get; set; }

    public DateTime? AgreementStartDate { get; set; }

    public string? ConsumerIndustryTypecode { get; set; }

    public string? ConsumerIndustryTypename { get; set; }

    public string? SegmentCode { get; set; }

    public string? IndustryCode { get; set; }

    public decimal? SecurityDepositAmount { get; set; }

    public string? IsNgo { get; set; }

    public string? IsExemptedGst { get; set; }

    public int? BillingCycleDays { get; set; }

    public ulong? IsParent { get; set; }

    public ulong? IsMultipleInvoiceAllowed { get; set; }

    /// <summary>
    /// (For Client Short Name)
    /// </summary>
    public string? ClientAlias { get; set; }

    public bool TransmissionFlag { get; set; }

    public string? DivisionCode { get; set; }

    public ulong? AutoSettlement { get; set; }

    /// <summary>
    /// using for COD booking
    /// </summary>
    public ulong? ReturnAmount { get; set; }

    /// <summary>
    /// Using for COD Retail Booking
    /// </summary>
    public ulong? IsPrepaid { get; set; }

    /// <summary>
    /// MALE/FEMALE
    /// </summary>
    public string? Gender { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public float? VendorPickupCharges { get; set; }

    public int? CommissionableMonth { get; set; }

    public int? RegisteredCityId { get; set; }

    public int? BusinessCityId { get; set; }

    public int? ShippingCityId { get; set; }

    public int? RegisteredAreaId { get; set; }

    public int? BusinessAreaId { get; set; }

    public int? ShippingAreaId { get; set; }

    public int? RegisteredSubAreaId { get; set; }

    public int? BusinessSubAreaId { get; set; }

    public int? ShippingSubAreaId { get; set; }

    public string? RegisteredCityName { get; set; }

    public string? BusinessCityName { get; set; }

    public string? ShippingCityName { get; set; }

    public string? RegisteredAreaName { get; set; }

    public string? BusinessAreaName { get; set; }

    public string? ShippingAreaName { get; set; }

    public string? RegisteredSubAreaName { get; set; }

    public string? BusinessSubAreaName { get; set; }

    public string? ShippingSubAreaName { get; set; }

    public int? CategoryOfCustomers { get; set; }

    public int? Sla { get; set; }

    public ulong? PayWithoutPaymentReceived { get; set; }

    public ulong? PrepaidShipmentExemption { get; set; }

    public bool? IsDeleted { get; set; }
}
