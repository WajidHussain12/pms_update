using System;
using System.Collections.Generic;

namespace PMS.Domain.Entities.kyc;

public partial class LssClientContactInfo
{
    public int Pocid { get; set; }

    public string? ClientId { get; set; }

    public string? CityId { get; set; }

    public string? ContactCategory { get; set; }

    public string? ContactType { get; set; }

    public string? ContactName { get; set; }

    public string? ContactEmail { get; set; }

    public string? ContactPhone { get; set; }

    public string? PocCity { get; set; }

    public string? IsAlert { get; set; }

    public string? Alert1 { get; set; }

    public string? Alert2 { get; set; }

    public string? Alert3 { get; set; }

    public string? Alert4 { get; set; }

    public string? PocLocation { get; set; }

    public string? PersonDesgination { get; set; }

    public string? EmployeeCode { get; set; }

    public string? RouteCode { get; set; }

    public string? RouteName { get; set; }

    public string? MasterRouteCode { get; set; }

    public string? MasterRouteName { get; set; }

    public int? SalePersonCommission { get; set; }

    public int? Updatedon { get; set; }

    public int? SaleId { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? IsEmail { get; set; }
}
