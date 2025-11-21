using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class HrEmployeepersonaldetail
{
    public string? EmpNo { get; set; }

    public DateTime? AppointDate { get; set; }

    public DateTime? LeftDate { get; set; }

    public string? Name { get; set; }

    public string? FName { get; set; }

    public string? MaritalStatus { get; set; }

    public string? Gender { get; set; }

    public string? PAddress1 { get; set; }

    public string? PAddress2 { get; set; }

    public string? PCountryCode { get; set; }

    public string? PCityCode { get; set; }

    public string? PPhone { get; set; }

    public string? TAddress1 { get; set; }

    public string? TAddress2 { get; set; }

    public string? TCityCode { get; set; }

    public string? TCountryCode { get; set; }

    public string? TPhone { get; set; }

    public string? CellContact1 { get; set; }

    public string? CellContact2 { get; set; }

    public string? EmergContact1 { get; set; }

    public string? EmergContact2 { get; set; }

    public string? Religion { get; set; }

    public string? Nationality { get; set; }

    public string? NicNo { get; set; }

    public string? BloodGrp { get; set; }

    public string? NtnNo { get; set; }

    public string? EobiNo { get; set; }

    public DateTime? BirthDate { get; set; }

    public string? BirthCountryCode { get; set; }

    public string? BirthCityCode { get; set; }

    public string? EmpStatus { get; set; }

    public string? MotherTongue { get; set; }

    public DateTime? MarriageDate { get; set; }

    public DateTime? RetirementDate { get; set; }

    public string? EmailAdd { get; set; }

    public string? MarkOfId { get; set; }

    public string? PassportNo { get; set; }

    public DateTime? PayrollStartDate { get; set; }

    public string? EmployeeType { get; set; }

    public string? Comments { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public byte[]? Photo { get; set; }

    public long? Attandanceid { get; set; }

    public string? EmpGlcode { get; set; }

    public string? DualJobApprove { get; set; }

    public string? GenerateSalary { get; set; }

    public string? EmpReplace { get; set; }

    public string? EmpWalletNumber { get; set; }

    public ulong? IsConfirmed { get; set; }

    public ulong? IsAllowWfh { get; set; }

    public int? JobTypeId { get; set; }

    public int? ThirdPartyId { get; set; }

    public ulong? IsExecutive { get; set; }

    public ulong? IsFiler { get; set; }
}
