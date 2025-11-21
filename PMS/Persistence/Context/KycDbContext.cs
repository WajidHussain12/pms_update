using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PMS.Domain.Entities.kyc;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace PMS.Infrastructure.Persistence.Context;

public partial class KycDbContext : DbContext
{
    public KycDbContext()
    {
    }

    public KycDbContext(DbContextOptions<KycDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<EcomBankList> EcomBankLists { get; set; }

    public virtual DbSet<EcomCityArea> EcomCityAreas { get; set; }

    public virtual DbSet<EcomCitySubarea> EcomCitySubareas { get; set; }

    public virtual DbSet<EcomMerchantFinance> EcomMerchantFinances { get; set; }

    public virtual DbSet<HrCity> HrCities { get; set; }

    public virtual DbSet<HrEmployeepersonaldetail> HrEmployeepersonaldetails { get; set; }

    public virtual DbSet<KycActivityLog> KycActivityLogs { get; set; }

    public virtual DbSet<LocalRouteDetail> LocalRouteDetails { get; set; }

    public virtual DbSet<LocalSalesTerritoryDetail> LocalSalesTerritoryDetails { get; set; }

    public virtual DbSet<LocalSalesTerritoryHead> LocalSalesTerritoryHeads { get; set; }

    public virtual DbSet<LssClientContactInfo> LssClientContactInfos { get; set; }

    public virtual DbSet<LssMerchantImage> LssMerchantImages { get; set; }

    public virtual DbSet<LssRefAccountType> LssRefAccountTypes { get; set; }

    public virtual DbSet<LssRefCashHandlingClientWise> LssRefCashHandlingClientWises { get; set; }

    public virtual DbSet<LssRefCashHandlingClientWiseBackup> LssRefCashHandlingClientWiseBackups { get; set; }

    public virtual DbSet<LssRefCashHandlingSlab> LssRefCashHandlingSlabs { get; set; }

    public virtual DbSet<LssRefCashHandlingSlabsBackup> LssRefCashHandlingSlabsBackups { get; set; }

    public virtual DbSet<LssRefCity> LssRefCities { get; set; }

    public virtual DbSet<LssRefClient> LssRefClients { get; set; }

    public virtual DbSet<LssRefClientBranch> LssRefClientBranches { get; set; }

    public virtual DbSet<LssRefClientCentral> LssRefClientCentrals { get; set; }

    public virtual DbSet<LssRefClientCentralName> LssRefClientCentralNames { get; set; }

    public virtual DbSet<LssRefClientCopy> LssRefClientCopies { get; set; }

    public virtual DbSet<LssRefClientParent> LssRefClientParents { get; set; }

    public virtual DbSet<LssRefClientValidation> LssRefClientValidations { get; set; }

    public virtual DbSet<LssRefConsumerIndustry> LssRefConsumerIndustries { get; set; }

    public virtual DbSet<LssRefConsumerIndustryType> LssRefConsumerIndustryTypes { get; set; }

    public virtual DbSet<LssRefConsumerSegment> LssRefConsumerSegments { get; set; }

    public virtual DbSet<LssRefConsumerType> LssRefConsumerTypes { get; set; }

    public virtual DbSet<LssRefContactsType> LssRefContactsTypes { get; set; }

    public virtual DbSet<LssRefDivision> LssRefDivisions { get; set; }

    public virtual DbSet<LssRefFuelChargesEcom> LssRefFuelChargesEcoms { get; set; }

    public virtual DbSet<LssRefFuelChargesEcomCopy> LssRefFuelChargesEcomCopies { get; set; }

    public virtual DbSet<LssRefFuelType> LssRefFuelTypes { get; set; }

    public virtual DbSet<LssRefInsuranceDetail> LssRefInsuranceDetails { get; set; }

    public virtual DbSet<LssRefInsuranceMaster> LssRefInsuranceMasters { get; set; }

    public virtual DbSet<LssRefPackage> LssRefPackages { get; set; }

    public virtual DbSet<LssRefProductDetail> LssRefProductDetails { get; set; }

    public virtual DbSet<LssRefProductMaster> LssRefProductMasters { get; set; }

    public virtual DbSet<LssRefRateMatrixCorporate> LssRefRateMatrixCorporates { get; set; }

    public virtual DbSet<LssRefRateMatrixCorporateAudittrail> LssRefRateMatrixCorporateAudittrails { get; set; }

    public virtual DbSet<LssRefRatingZone> LssRefRatingZones { get; set; }

    public virtual DbSet<LssRefService> LssRefServices { get; set; }

    public virtual DbSet<LssRefServicesCategory> LssRefServicesCategories { get; set; }

    public virtual DbSet<LssRefStandardTerrifEcom> LssRefStandardTerrifEcoms { get; set; }

    public virtual DbSet<LssRefZoneMatrix> LssRefZoneMatrices { get; set; }

    public virtual DbSet<OmsLeopardsCity> OmsLeopardsCities { get; set; }

    public virtual DbSet<TriggerLog> TriggerLogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=172.16.1.89;database=kyc;uid=Moazzam;pwd=Moaz8@123;sslmode=none", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.18-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("PRIMARY");

            entity
                .ToTable("city")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.CityId)
                .ValueGeneratedNever()
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id");
            entity.Property(e => e.Activity)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("activity");
            entity.Property(e => e.Barcode)
                .HasMaxLength(45)
                .HasColumnName("barcode");
            entity.Property(e => e.CityIdMbag)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id_mbag");
            entity.Property(e => e.CityIdMix)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id_mix");
            entity.Property(e => e.CityIdPbag)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id_pbag");
            entity.Property(e => e.CityName)
                .HasMaxLength(45)
                .HasColumnName("city_name");
            entity.Property(e => e.CityShortName)
                .HasMaxLength(45)
                .HasColumnName("City_Short_Name");
            entity.Property(e => e.CityType)
                .HasMaxLength(15)
                .HasColumnName("city_type");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.MMixType)
                .HasMaxLength(45)
                .HasColumnName("m_mix_type");
            entity.Property(e => e.MTransitType)
                .HasMaxLength(45)
                .HasColumnName("m_transit_type");
            entity.Property(e => e.PTransitType)
                .HasMaxLength(45)
                .HasColumnName("p_transit_type");
            entity.Property(e => e.Province)
                .HasMaxLength(45)
                .HasColumnName("province");
            entity.Property(e => e.Zone)
                .HasMaxLength(45)
                .HasColumnName("zone");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => new { e.ClntId, e.CityId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("client")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => new { e.CityId, e.RecoveryCity, e.Lut }, "Index_3");

            entity.Property(e => e.ClntId)
                .HasMaxLength(7)
                .HasColumnName("CLNT_ID");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("City_id");
            entity.Property(e => e.AccTransferDate).HasColumnName("acc_transfer_date");
            entity.Property(e => e.AcntCloseDate).HasColumnName("ACNT_CLOSE_DATE");
            entity.Property(e => e.AcntOpenDate).HasColumnName("ACNT_OPEN_DATE");
            entity.Property(e => e.Activity)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("activity");
            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.Cell1).HasMaxLength(30);
            entity.Property(e => e.Cell2).HasMaxLength(30);
            entity.Property(e => e.Cell3).HasMaxLength(30);
            entity.Property(e => e.ClntBranch)
                .HasMaxLength(50)
                .HasColumnName("clnt_branch");
            entity.Property(e => e.ClntName)
                .HasMaxLength(50)
                .HasColumnName("CLNT_NAME");
            entity.Property(e => e.ClntStatusCode)
                .HasMaxLength(10)
                .HasColumnName("CLNT_STATUS_CODE");
            entity.Property(e => e.CnicNo)
                .HasMaxLength(25)
                .HasColumnName("cnic_no");
            entity.Property(e => e.ContPerson1)
                .HasMaxLength(30)
                .HasColumnName("CONT_PERSON1");
            entity.Property(e => e.ContPerson2)
                .HasMaxLength(30)
                .HasColumnName("CONT_PERSON2");
            entity.Property(e => e.ContPerson3)
                .HasMaxLength(30)
                .HasColumnName("CONT_PERSON3");
            entity.Property(e => e.CourId)
                .HasMaxLength(5)
                .HasColumnName("Cour_id");
            entity.Property(e => e.Cp1Designation)
                .HasMaxLength(20)
                .HasColumnName("CP1_DESIGNATION");
            entity.Property(e => e.Cp2Designation)
                .HasMaxLength(20)
                .HasColumnName("CP2_DESIGNATION");
            entity.Property(e => e.Cp3Designation)
                .HasMaxLength(20)
                .HasColumnName("CP3_DESIGNATION");
            entity.Property(e => e.Discount).HasColumnType("tinyint(3) unsigned");
            entity.Property(e => e.Email).HasMaxLength(250);
            entity.Property(e => e.FaxNo)
                .HasMaxLength(15)
                .HasColumnName("Fax_No");
            entity.Property(e => e.FuelFactor)
                .HasDefaultValueSql("'0'")
                .HasColumnName("fuel_factor");
            entity.Property(e => e.Gst)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("GST");
            entity.Property(e => e.GstNo)
                .HasMaxLength(20)
                .HasColumnName("GST_NO");
            entity.Property(e => e.HalfMonthBilling)
                .HasDefaultValueSql("'0'")
                .HasColumnType("tinyint(4)")
                .HasColumnName("half_month_billing");
            entity.Property(e => e.HandlingCharges)
                .HasPrecision(9, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("handling_charges");
            entity.Property(e => e.Insurance)
                .HasDefaultValueSql("'0'")
                .HasColumnName("insurance");
            entity.Property(e => e.Logistic)
                .HasDefaultValueSql("'0'")
                .HasColumnType("tinyint(2) unsigned")
                .HasColumnName("logistic");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.MinimumBilling)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("minimum_billing");
            entity.Property(e => e.NtnNo)
                .HasMaxLength(12)
                .HasColumnName("NTN_NO");
            entity.Property(e => e.RecByComm)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("REC_BY_COMM");
            entity.Property(e => e.RecoverId)
                .HasMaxLength(5)
                .HasColumnName("Recover_id");
            entity.Property(e => e.RecoveryCity)
                .HasMaxLength(5)
                .HasColumnName("recovery_city");
            entity.Property(e => e.RefByComm)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("REF_BY_COMM");
            entity.Property(e => e.RefId)
                .HasMaxLength(5)
                .HasColumnName("Ref_id");
            entity.Property(e => e.Registered)
                .HasDefaultValueSql("'0'")
                .HasColumnType("tinyint(2) unsigned");
            entity.Property(e => e.SalByComm)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("SAL_BY_COMM");
            entity.Property(e => e.SaleId)
                .HasMaxLength(5)
                .HasColumnName("Sale_id");
            entity.Property(e => e.TaxCategory)
                .HasMaxLength(30)
                .HasColumnName("tax_category");
            entity.Property(e => e.UserId)
                .HasMaxLength(5)
                .HasColumnName("user_id");
        });

        modelBuilder.Entity<EcomBankList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("ecom_bank_list", tb => tb.HasComment("Banks list added by admin"));

            entity.HasIndex(e => e.BankTypeId, "ecom_bank_list/ecom_bank_type");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminUserId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_user_id");
            entity.Property(e => e.BankName)
                .HasMaxLength(100)
                .HasColumnName("bank_name");
            entity.Property(e => e.BankTypeId)
                .HasColumnType("int(11) unsigned")
                .HasColumnName("bank_type_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_deleted");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<EcomCityArea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("ecom_city_areas");

            entity.HasIndex(e => new { e.CityId, e.AreaTitle }, "ecom_unique_city_area").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AreaTitle)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("area_title");
            entity.Property(e => e.CityId)
                .HasColumnType("int(11)")
                .HasColumnName("city_id");
            entity.Property(e => e.CreatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_deleted");
            entity.Property(e => e.IsOther)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_Other");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<EcomCitySubarea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("ecom_city_subareas")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.AreaId, "ecom_subarea/ecom_area");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AreaId)
                .HasColumnType("int(11)")
                .HasColumnName("area_id");
            entity.Property(e => e.CreatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_deleted");
            entity.Property(e => e.IsOther)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_Other");
            entity.Property(e => e.SubareaTitle)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("subarea_title");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Area).WithMany(p => p.EcomCitySubareas)
                .HasForeignKey(d => d.AreaId)
                .HasConstraintName("ecom_subarea/ecom_area");
        });

        modelBuilder.Entity<EcomMerchantFinance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("ecom_merchant_finance", tb => tb.HasComment("Client or merchant finance details data"));

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.BankAcNo)
                .HasMaxLength(50)
                .HasColumnName("bank_ac_no");
            entity.Property(e => e.BankAcTitle)
                .HasMaxLength(150)
                .HasColumnName("bank_ac_title");
            entity.Property(e => e.BankBranch)
                .HasMaxLength(100)
                .HasColumnName("bank_branch");
            entity.Property(e => e.BankId)
                .HasColumnType("int(11)")
                .HasColumnName("bank_id");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("city_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.IbanNo)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("iban_no");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_deleted");
            entity.Property(e => e.IsPush)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(6)")
                .HasColumnName("is_push");
            entity.Property(e => e.MerchantId)
                .HasColumnType("int(11)")
                .HasColumnName("merchant_id");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<HrCity>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("PRIMARY");

            entity
                .ToTable("hr_city")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.CountryCode, "fk_city_Country_idx");

            entity.HasIndex(e => e.ProvCode, "fk_city_Province_idx");

            entity.HasIndex(e => e.RzoneCode, "fk_city_RZone_idx");

            entity.Property(e => e.Code).HasMaxLength(3);
            entity.Property(e => e.BranchLocation).HasColumnType("int(11)");
            entity.Property(e => e.CountryCode).HasMaxLength(3);
            entity.Property(e => e.CreatedBy).HasMaxLength(3);
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.FullName).HasMaxLength(45);
            entity.Property(e => e.ProvCode).HasMaxLength(3);
            entity.Property(e => e.RzoneCode)
                .HasMaxLength(3)
                .HasColumnName("RZoneCode");
            entity.Property(e => e.ShortName).HasMaxLength(10);
            entity.Property(e => e.StationId)
                .HasMaxLength(5)
                .HasColumnName("station_id");
            entity.Property(e => e.UpdatedBy).HasMaxLength(3);
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("Updated_Date");
        });

        modelBuilder.Entity<HrEmployeepersonaldetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("hr_employeepersonaldetail")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.EmpNo, "Index_1");

            entity.Property(e => e.AppointDate)
                .HasColumnType("datetime")
                .HasColumnName("APPOINT_DATE");
            entity.Property(e => e.Attandanceid)
                .HasColumnType("bigint(20)")
                .HasColumnName("attandanceid");
            entity.Property(e => e.BirthCityCode)
                .HasMaxLength(9)
                .HasColumnName("BIRTH_CITY_CODE");
            entity.Property(e => e.BirthCountryCode)
                .HasMaxLength(9)
                .HasColumnName("BIRTH_COUNTRY_CODE");
            entity.Property(e => e.BirthDate)
                .HasColumnType("datetime")
                .HasColumnName("BIRTH_DATE");
            entity.Property(e => e.BloodGrp)
                .HasMaxLength(60)
                .HasColumnName("BLOOD_GRP");
            entity.Property(e => e.CellContact1)
                .HasMaxLength(60)
                .HasColumnName("CELL_CONTACT_1");
            entity.Property(e => e.CellContact2)
                .HasMaxLength(60)
                .HasColumnName("CELL_CONTACT_2");
            entity.Property(e => e.Comments).HasMaxLength(900);
            entity.Property(e => e.CreatedBy).HasMaxLength(9);
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.DualJobApprove)
                .HasMaxLength(6)
                .HasColumnName("dual_job_approve");
            entity.Property(e => e.EmailAdd)
                .HasMaxLength(135)
                .HasColumnName("EMAIL_ADD");
            entity.Property(e => e.EmergContact1)
                .HasMaxLength(60)
                .HasColumnName("EMERG_CONTACT_1");
            entity.Property(e => e.EmergContact2)
                .HasMaxLength(60)
                .HasColumnName("EMERG_CONTACT_2");
            entity.Property(e => e.EmpGlcode)
                .HasMaxLength(42)
                .HasColumnName("emp_glcode");
            entity.Property(e => e.EmpNo)
                .HasMaxLength(42)
                .HasColumnName("EMP_NO");
            entity.Property(e => e.EmpReplace)
                .HasMaxLength(42)
                .HasColumnName("emp_replace");
            entity.Property(e => e.EmpStatus)
                .HasMaxLength(3)
                .HasColumnName("EMP_STATUS");
            entity.Property(e => e.EmpWalletNumber)
                .HasMaxLength(135)
                .HasColumnName("Emp_WalletNumber");
            entity.Property(e => e.EmployeeType)
                .HasMaxLength(9)
                .HasColumnName("EMPLOYEE_TYPE");
            entity.Property(e => e.EobiNo)
                .HasMaxLength(135)
                .HasColumnName("EOBI_NO");
            entity.Property(e => e.FName)
                .HasMaxLength(135)
                .HasColumnName("F_NAME");
            entity.Property(e => e.Gender)
                .HasMaxLength(3)
                .HasColumnName("GENDER");
            entity.Property(e => e.GenerateSalary)
                .HasMaxLength(3)
                .HasColumnName("generate_salary");
            entity.Property(e => e.IsAllowWfh)
                .HasColumnType("bit(1)")
                .HasColumnName("IsAllowWFH");
            entity.Property(e => e.IsConfirmed).HasColumnType("bit(1)");
            entity.Property(e => e.IsExecutive).HasColumnType("bit(1)");
            entity.Property(e => e.IsFiler).HasColumnType("bit(1)");
            entity.Property(e => e.JobTypeId).HasColumnType("int(2)");
            entity.Property(e => e.LeftDate)
                .HasColumnType("datetime")
                .HasColumnName("LEFT_DATE");
            entity.Property(e => e.MaritalStatus)
                .HasMaxLength(3)
                .HasColumnName("MARITAL_STATUS");
            entity.Property(e => e.MarkOfId)
                .HasMaxLength(135)
                .HasColumnName("MARK_OF_ID");
            entity.Property(e => e.MarriageDate)
                .HasColumnType("datetime")
                .HasColumnName("MARRIAGE_DATE");
            entity.Property(e => e.MotherTongue)
                .HasMaxLength(300)
                .HasColumnName("MOTHER_TONGUE");
            entity.Property(e => e.Name)
                .HasMaxLength(135)
                .HasColumnName("NAME");
            entity.Property(e => e.Nationality)
                .HasMaxLength(135)
                .HasColumnName("NATIONALITY");
            entity.Property(e => e.NicNo)
                .HasMaxLength(60)
                .HasColumnName("NIC_NO");
            entity.Property(e => e.NtnNo)
                .HasMaxLength(135)
                .HasColumnName("NTN_NO");
            entity.Property(e => e.PAddress1)
                .HasMaxLength(750)
                .HasColumnName("P_ADDRESS_1");
            entity.Property(e => e.PAddress2)
                .HasMaxLength(300)
                .HasColumnName("P_ADDRESS_2");
            entity.Property(e => e.PCityCode)
                .HasMaxLength(9)
                .HasColumnName("P_CITY_CODE");
            entity.Property(e => e.PCountryCode)
                .HasMaxLength(9)
                .HasColumnName("P_COUNTRY_CODE");
            entity.Property(e => e.PPhone)
                .HasMaxLength(135)
                .HasColumnName("P_PHONE");
            entity.Property(e => e.PassportNo)
                .HasMaxLength(135)
                .HasColumnName("PASSPORT_NO");
            entity.Property(e => e.PayrollStartDate)
                .HasColumnType("datetime")
                .HasColumnName("PAYROLL_START_DATE");
            entity.Property(e => e.Photo).HasColumnName("photo");
            entity.Property(e => e.Religion)
                .HasMaxLength(90)
                .HasColumnName("RELIGION");
            entity.Property(e => e.RetirementDate)
                .HasColumnType("datetime")
                .HasColumnName("RETIREMENT_DATE");
            entity.Property(e => e.TAddress1)
                .HasMaxLength(750)
                .HasColumnName("T_ADDRESS_1");
            entity.Property(e => e.TAddress2)
                .HasMaxLength(300)
                .HasColumnName("T_ADDRESS_2");
            entity.Property(e => e.TCityCode)
                .HasMaxLength(9)
                .HasColumnName("T_CITY_CODE");
            entity.Property(e => e.TCountryCode)
                .HasMaxLength(9)
                .HasColumnName("T_COUNTRY_CODE");
            entity.Property(e => e.TPhone)
                .HasMaxLength(135)
                .HasColumnName("T_PHONE");
            entity.Property(e => e.ThirdPartyId)
                .HasColumnType("int(9)")
                .HasColumnName("ThirdPartyID");
            entity.Property(e => e.UpdatedBy).HasMaxLength(9);
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("Updated_Date");
        });

        modelBuilder.Entity<KycActivityLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PRIMARY");

            entity
                .ToTable("kyc_activity_log")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.LogId)
                .HasColumnType("int(15)")
                .HasColumnName("log_id");
            entity.Property(e => e.ActivityMessage)
                .HasMaxLength(100)
                .HasColumnName("activity_message");
            entity.Property(e => e.ClientId)
                .HasMaxLength(30)
                .HasColumnName("client_id");
            entity.Property(e => e.DateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("date_time");
            entity.Property(e => e.Description)
                .HasMaxLength(300)
                .HasColumnName("description");
            entity.Property(e => e.TariffId)
                .HasColumnType("int(11)")
                .HasColumnName("tariff_id");
            entity.Property(e => e.UserId)
                .HasColumnType("int(20)")
                .HasColumnName("user_id");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .HasColumnName("user_name");
        });

        modelBuilder.Entity<LocalRouteDetail>(entity =>
        {
            entity.HasKey(e => new { e.LocalRouteDetailsId, e.LocalRouteHeadId, e.HubId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0 });

            entity
                .ToTable("local_route_details")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => new { e.LocalRouteHeadId, e.LocalRouteDetails, e.BranchId }, "Index_2").IsUnique();

            entity.Property(e => e.LocalRouteDetailsId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("local_route_details_id");
            entity.Property(e => e.LocalRouteHeadId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("local_route_head_id");
            entity.Property(e => e.HubId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("hub_id");
            entity.Property(e => e.BranchId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("branch_id");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.Incentive).HasColumnName("incentive");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.LocalRouteDetails)
                .HasMaxLength(100)
                .HasColumnName("local_route_details");
            entity.Property(e => e.LocalRouteDetailsCode)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("local_route_details_code");
            entity.Property(e => e.ModifiedBy)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("modified_by");
            entity.Property(e => e.ModifiedDate)
                .HasColumnType("datetime")
                .HasColumnName("modified_date");
            entity.Property(e => e.OldRouteCode)
                .HasMaxLength(5)
                .HasColumnName("old_route_code");
            entity.Property(e => e.Remarks)
                .HasMaxLength(250)
                .HasColumnName("remarks");
            entity.Property(e => e.RouteCategory)
                .HasMaxLength(50)
                .HasColumnName("route_category");
            entity.Property(e => e.RouteType)
                .HasMaxLength(100)
                .HasColumnName("route_Type");
            entity.Property(e => e.RouteTypeId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("route_Type_id");
        });

        modelBuilder.Entity<LocalSalesTerritoryDetail>(entity =>
        {
            entity.HasKey(e => e.LocalSalesTerritoryDetailsId).HasName("PRIMARY");

            entity.ToTable("local_sales_territory_details");

            entity.Property(e => e.LocalSalesTerritoryDetailsId)
                .HasColumnType("int(10)")
                .HasColumnName("local_sales_territory_details_id");
            entity.Property(e => e.BranchId)
                .HasColumnType("int(10)")
                .HasColumnName("branch_id");
            entity.Property(e => e.CreatedBy)
                .HasComment("for Creator User Id")
                .HasColumnType("int(10)")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedOnUtc)
                .HasComment("for Created Datetime")
                .HasColumnType("datetime")
                .HasColumnName("created_on_utc");
            entity.Property(e => e.ExpiryDate)
                .HasColumnType("datetime")
                .HasColumnName("expiry_date");
            entity.Property(e => e.Incentive).HasColumnName("incentive");
            entity.Property(e => e.IsActive)
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.LocalSalesTerritoryDetailsCode)
                .HasMaxLength(20)
                .HasColumnName("local_sales_territory_details_code");
            entity.Property(e => e.LocalSalesTerritoryDetailsName)
                .HasMaxLength(100)
                .HasColumnName("local_sales_territory_details_name");
            entity.Property(e => e.LocalSalesTerritoryHeadCode)
                .HasMaxLength(20)
                .HasColumnName("local_sales_territory_head_code");
            entity.Property(e => e.RouteCategory)
                .HasMaxLength(50)
                .HasColumnName("route_category");
            entity.Property(e => e.RouteTypeId)
                .HasColumnType("int(10)")
                .HasColumnName("route_type_id");
            entity.Property(e => e.RouteTypeName)
                .HasMaxLength(100)
                .HasColumnName("route_type_name");
            entity.Property(e => e.UpdatedBy)
                .HasComment("for Updater User Id")
                .HasColumnType("int(10)")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOnUtc)
                .HasComment("for Updated Datetime")
                .HasColumnType("datetime")
                .HasColumnName("updated_on_utc");
        });

        modelBuilder.Entity<LocalSalesTerritoryHead>(entity =>
        {
            entity.HasKey(e => e.LocalSalesTerritoryHeadId).HasName("PRIMARY");

            entity.ToTable("local_sales_territory_head");

            entity.Property(e => e.LocalSalesTerritoryHeadId)
                .HasColumnType("int(10)")
                .HasColumnName("local_sales_territory_head_id");
            entity.Property(e => e.BranchId)
                .HasColumnType("int(10)")
                .HasColumnName("branch_id");
            entity.Property(e => e.ChiefEmpNo)
                .HasColumnType("int(10)")
                .HasColumnName("chief_emp_no");
            entity.Property(e => e.ChiefName)
                .HasMaxLength(100)
                .HasColumnName("chief_name");
            entity.Property(e => e.CreatedBy)
                .HasComment("For Creator User Id")
                .HasColumnType("int(10)")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedOnUtc)
                .HasComment("For Created Datetime")
                .HasColumnType("datetime")
                .HasColumnName("created_on_utc");
            entity.Property(e => e.Division)
                .HasMaxLength(50)
                .HasColumnName("division");
            entity.Property(e => e.HubId)
                .HasColumnType("int(10)")
                .HasColumnName("hub_id");
            entity.Property(e => e.IsActive)
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.LocalSalesTerritoryHeadCode)
                .HasMaxLength(20)
                .HasColumnName("local_sales_territory_head_code");
            entity.Property(e => e.LocalSalesTerritoryHeadName)
                .HasMaxLength(100)
                .HasColumnName("local_sales_territory_head_name");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.UpdatedBy)
                .HasComment("for Updater User Id")
                .HasColumnType("int(10)")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOnUtc)
                .HasComment("for Updated Datetime")
                .HasColumnType("datetime")
                .HasColumnName("updated_on_utc");
        });

        modelBuilder.Entity<LssClientContactInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("lss_client_contact_info");

            entity.HasIndex(e => e.Pocid, "pocid");

            entity.Property(e => e.Alert1).HasMaxLength(100);
            entity.Property(e => e.Alert2).HasMaxLength(100);
            entity.Property(e => e.Alert3).HasMaxLength(100);
            entity.Property(e => e.Alert4).HasMaxLength(100);
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("City_ID");
            entity.Property(e => e.ClientId)
                .HasMaxLength(7)
                .HasColumnName("client_id");
            entity.Property(e => e.ContactCategory)
                .HasMaxLength(200)
                .HasColumnName("Contact_Category");
            entity.Property(e => e.ContactEmail)
                .HasMaxLength(100)
                .HasColumnName("Contact_Email");
            entity.Property(e => e.ContactName)
                .HasMaxLength(200)
                .HasColumnName("Contact_Name");
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(100)
                .HasColumnName("Contact_Phone");
            entity.Property(e => e.ContactType)
                .HasMaxLength(200)
                .HasColumnName("Contact_Type");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.EmployeeCode)
                .HasMaxLength(100)
                .HasColumnName("employee_code");
            entity.Property(e => e.IsAlert).HasMaxLength(10);
            entity.Property(e => e.IsEmail)
                .HasMaxLength(100)
                .HasColumnName("Is_Email");
            entity.Property(e => e.MasterRouteCode)
                .HasMaxLength(20)
                .HasColumnName("master_route_code");
            entity.Property(e => e.MasterRouteName)
                .HasMaxLength(200)
                .HasColumnName("master_route_name");
            entity.Property(e => e.PersonDesgination)
                .HasMaxLength(100)
                .HasColumnName("Person_Desgination");
            entity.Property(e => e.PocCity)
                .HasMaxLength(10)
                .HasColumnName("Poc_City");
            entity.Property(e => e.PocLocation)
                .HasMaxLength(100)
                .HasColumnName("Poc_Location");
            entity.Property(e => e.Pocid)
                .ValueGeneratedOnAdd()
                .HasColumnType("int(11)")
                .HasColumnName("pocid");
            entity.Property(e => e.RouteCode)
                .HasMaxLength(20)
                .HasColumnName("route_code");
            entity.Property(e => e.RouteName)
                .HasMaxLength(200)
                .HasColumnName("route_name");
            entity.Property(e => e.SaleId)
                .HasColumnType("int(20)")
                .HasColumnName("Sale_id");
            entity.Property(e => e.SalePersonCommission)
                .HasColumnType("int(11)")
                .HasColumnName("Sale_Person_Commission");
            entity.Property(e => e.Updatedon)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(5)")
                .HasColumnName("updatedon");
        });

        modelBuilder.Entity<LssMerchantImage>(entity =>
        {
            entity.HasKey(e => e.ImageId).HasName("PRIMARY");

            entity.ToTable("lss_merchant_image");

            entity.Property(e => e.ImageId)
                .HasColumnType("int(11)")
                .HasColumnName("image_id");
            entity.Property(e => e.ActivityMessage)
                .HasMaxLength(20)
                .HasColumnName("activity_message");
            entity.Property(e => e.ClientId)
                .HasMaxLength(10)
                .HasColumnName("client_id");
            entity.Property(e => e.DateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("date_time");
            entity.Property(e => e.ImagePath).HasColumnName("image_path");
            entity.Property(e => e.IsImage)
                .HasColumnType("tinyint(3)")
                .HasColumnName("is_image");
        });

        modelBuilder.Entity<LssRefAccountType>(entity =>
        {
            entity.HasKey(e => e.AccountTypeCode).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_account_types")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.AccountTypeId, "Account_type_id");

            entity.Property(e => e.AccountTypeCode)
                .HasMaxLength(10)
                .HasColumnName("account_type_code");
            entity.Property(e => e.AccountTypeId)
                .ValueGeneratedOnAdd()
                .HasColumnType("int(11)")
                .HasColumnName("Account_type_id");
            entity.Property(e => e.AccountTypeName)
                .HasMaxLength(50)
                .HasColumnName("account_type_name");
            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasColumnName("created_on");
            entity.Property(e => e.IsActive)
                .HasColumnType("int(1)")
                .HasColumnName("is_active");
        });

        modelBuilder.Entity<LssRefCashHandlingClientWise>(entity =>
        {
            entity.HasKey(e => e.HandlingDetailId).HasName("PRIMARY");

            entity.ToTable("lss_ref_cash_handling_client_wise");

            entity.HasIndex(e => e.CorporateTariffId, "indx_c_tariff_id");

            entity.HasIndex(e => e.LcsClientId, "indx_client_id");

            entity.HasIndex(e => e.CreatedDate, "indx_date_mo");

            entity.Property(e => e.HandlingDetailId)
                .HasColumnType("int(11)")
                .HasColumnName("handling_detail_id");
            entity.Property(e => e.AboveChargesRate).HasColumnName("above_charges_rate");
            entity.Property(e => e.AboveChargesType)
                .HasMaxLength(20)
                .HasColumnName("above_charges_type");
            entity.Property(e => e.ApplicableDate).HasColumnName("applicable_date");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("city_id");
            entity.Property(e => e.CompanyId)
                .HasColumnType("int(11)")
                .HasColumnName("company_id");
            entity.Property(e => e.CorporateTariffId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Corporate_tariff_id");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(20)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.HandlingId)
                .HasComment("FK-lss_ref_cash_handling_slabs")
                .HasColumnType("int(11)")
                .HasColumnName("handling_id");
            entity.Property(e => e.LcsClientId)
                .HasMaxLength(10)
                .HasColumnName("lcs_client_id");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(20)
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime")
                .HasColumnName("updated_date");
        });

        modelBuilder.Entity<LssRefCashHandlingClientWiseBackup>(entity =>
        {
            entity.HasKey(e => e.HandlingDetailId).HasName("PRIMARY");

            entity.ToTable("lss_ref_cash_handling_client_wise_backup");

            entity.HasIndex(e => e.CorporateTariffId, "indx_c_tariff_id");

            entity.HasIndex(e => e.LcsClientId, "indx_client_id");

            entity.HasIndex(e => e.CreatedDate, "indx_date_mo");

            entity.Property(e => e.HandlingDetailId)
                .HasColumnType("int(11)")
                .HasColumnName("handling_detail_id");
            entity.Property(e => e.AboveChargesRate).HasColumnName("above_charges_rate");
            entity.Property(e => e.AboveChargesType)
                .HasMaxLength(20)
                .HasColumnName("above_charges_type");
            entity.Property(e => e.ApplicableDate).HasColumnName("applicable_date");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("city_id");
            entity.Property(e => e.CompanyId)
                .HasColumnType("int(11)")
                .HasColumnName("company_id");
            entity.Property(e => e.CorporateTariffId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Corporate_tariff_id");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(20)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.HandlingId)
                .HasComment("FK-lss_ref_cash_handling_slabs")
                .HasColumnType("int(11)")
                .HasColumnName("handling_id");
            entity.Property(e => e.LcsClientId)
                .HasMaxLength(10)
                .HasColumnName("lcs_client_id");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(20)
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime")
                .HasColumnName("updated_date");
        });

        modelBuilder.Entity<LssRefCashHandlingSlab>(entity =>
        {
            entity.HasKey(e => e.HandlingId).HasName("PRIMARY");

            entity.ToTable("lss_ref_cash_handling_slabs");

            entity.Property(e => e.HandlingId)
                .HasColumnType("int(11)")
                .HasColumnName("handling_id");
            entity.Property(e => e.ChargesAmount).HasColumnName("charges_amount");
            entity.Property(e => e.ChargesType)
                .HasMaxLength(20)
                .HasColumnName("charges_type");
            entity.Property(e => e.ClientId)
                .HasMaxLength(10)
                .HasColumnName("client_id");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(20)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(10)
                .HasColumnName("division_code");
            entity.Property(e => e.FromAmount).HasColumnName("from_amount");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(10)
                .HasColumnName("product_code");
            entity.Property(e => e.Rate)
                .HasDefaultValueSql("'0'")
                .HasColumnName("rate");
            entity.Property(e => e.RateType)
                .HasMaxLength(20)
                .HasComment("Fixed / Percentage")
                .HasColumnName("rate_type");
            entity.Property(e => e.ServiceCategoryCode)
                .HasMaxLength(10)
                .HasColumnName("service_category_code");
            entity.Property(e => e.ServiceCode)
                .HasMaxLength(10)
                .HasColumnName("service_code");
            entity.Property(e => e.ToAmount).HasColumnName("to_amount");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(20)
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("updated_date");
        });

        modelBuilder.Entity<LssRefCashHandlingSlabsBackup>(entity =>
        {
            entity.HasKey(e => e.HandlingId).HasName("PRIMARY");

            entity.ToTable("lss_ref_cash_handling_slabs_backup");

            entity.Property(e => e.HandlingId)
                .HasColumnType("int(11)")
                .HasColumnName("handling_id");
            entity.Property(e => e.ChargesAmount).HasColumnName("charges_amount");
            entity.Property(e => e.ChargesType)
                .HasMaxLength(20)
                .HasColumnName("charges_type");
            entity.Property(e => e.ClientId)
                .HasMaxLength(10)
                .HasColumnName("client_id");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(20)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(10)
                .HasColumnName("division_code");
            entity.Property(e => e.FromAmount).HasColumnName("from_amount");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(10)
                .HasColumnName("product_code");
            entity.Property(e => e.Rate)
                .HasDefaultValueSql("'0'")
                .HasColumnName("rate");
            entity.Property(e => e.RateType)
                .HasMaxLength(20)
                .HasComment("Fixed / Percentage")
                .HasColumnName("rate_type");
            entity.Property(e => e.ServiceCategoryCode)
                .HasMaxLength(10)
                .HasColumnName("service_category_code");
            entity.Property(e => e.ServiceCode)
                .HasMaxLength(10)
                .HasColumnName("service_code");
            entity.Property(e => e.ToAmount).HasColumnName("to_amount");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(20)
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("updated_date");
        });

        modelBuilder.Entity<LssRefCity>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_city")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.CityId)
                .ValueGeneratedNever()
                .HasComment("Auto Generate-PK")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id");
            entity.Property(e => e.Activity)
                .HasDefaultValueSql("'0000-00-00 00:00:00'")
                .HasColumnType("timestamp")
                .HasColumnName("activity");
            entity.Property(e => e.Barcode)
                .HasMaxLength(45)
                .HasColumnName("barcode");
            entity.Property(e => e.BillingCityId)
                .HasColumnType("int(11)")
                .HasColumnName("Billing_City_id");
            entity.Property(e => e.CityIdMbag)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id_mbag");
            entity.Property(e => e.CityIdMix)
                .HasComment("used as city based commission percent")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id_mix");
            entity.Property(e => e.CityIdPbag)
                .HasComment("M-FOR MTDs / S-Same day")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id_pbag");
            entity.Property(e => e.CityName)
                .HasMaxLength(45)
                .HasComment("592-KHI/789-LHE etc")
                .HasColumnName("city_name");
            entity.Property(e => e.CityShortName)
                .HasMaxLength(45)
                .HasComment("592-KHI/789-LHE etc")
                .HasColumnName("City_Short_Name");
            entity.Property(e => e.CityType)
                .HasMaxLength(15)
                .HasColumnName("city_type");
            entity.Property(e => e.ColorZone)
                .HasMaxLength(30)
                .HasColumnName("color_zone");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.DateCreated)
                .HasComment("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.IsDelete)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.MMixType)
                .HasMaxLength(45)
                .HasColumnName("m_mix_type");
            entity.Property(e => e.MTransitType)
                .HasMaxLength(45)
                .HasColumnName("m_transit_type");
            entity.Property(e => e.OleActive)
                .HasMaxLength(1)
                .HasComment("Y/N, ole station check with this table")
                .HasColumnName("ole_active");
            entity.Property(e => e.OleZone)
                .HasMaxLength(30)
                .HasColumnName("ole_zone");
            entity.Property(e => e.OsaNsa)
                .HasMaxLength(5)
                .HasComment("OSA/NSA Flag")
                .HasColumnName("osa_nsa");
            entity.Property(e => e.PTransitType)
                .HasMaxLength(45)
                .HasColumnName("p_transit_type");
            entity.Property(e => e.Province)
                .HasMaxLength(45)
                .HasComment("Express/ OLE/INTL/GIFTWIFTS")
                .HasColumnName("province");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updated_by");
            entity.Property(e => e.WsaleZone)
                .HasMaxLength(30)
                .HasColumnName("wsale_zone");
            entity.Property(e => e.Zone)
                .HasMaxLength(45)
                .HasComment("MTD/MTD-5KG/MTD-10KG/SAME DAY")
                .HasColumnName("zone");
        });

        modelBuilder.Entity<LssRefClient>(entity =>
        {
            entity.HasKey(e => new { e.ClntId, e.CityId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("lss_ref_client")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => new { e.CityId, e.RecoveryCity, e.Lut }, "Index_3");

            entity.Property(e => e.ClntId)
                .HasMaxLength(7)
                .HasColumnName("CLNT_ID");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("City_id");
            entity.Property(e => e.AccTransferDate).HasColumnName("acc_transfer_date");
            entity.Property(e => e.AccountClosingDate)
                .HasColumnType("datetime")
                .HasColumnName("Account_Closing_Date");
            entity.Property(e => e.AccountOpenDate)
                .HasColumnType("datetime")
                .HasColumnName("Account_Open_Date");
            entity.Property(e => e.AccoutType)
                .HasMaxLength(150)
                .HasColumnName("Accout_Type");
            entity.Property(e => e.AcntCloseDate).HasColumnName("ACNT_CLOSE_DATE");
            entity.Property(e => e.AcntOpenDate).HasColumnName("ACNT_OPEN_DATE");
            entity.Property(e => e.Activity)
                .HasComment("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("activity");
            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.AgreementEndDate)
                .HasColumnType("datetime")
                .HasColumnName("Agreement_End_Date");
            entity.Property(e => e.AgreementStartDate)
                .HasColumnType("datetime")
                .HasColumnName("Agreement_Start_Date");
            entity.Property(e => e.AutoSettlement)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)")
                .HasColumnName("auto_settlement");
            entity.Property(e => e.BillingCycleDays)
                .HasDefaultValueSql("'30'")
                .HasColumnType("int(11)")
                .HasColumnName("Billing_cycle_days");
            entity.Property(e => e.BusinessAddress)
                .HasMaxLength(500)
                .HasColumnName("Business_Address");
            entity.Property(e => e.BusinessAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Business_Area_Id");
            entity.Property(e => e.BusinessAreaName)
                .HasMaxLength(100)
                .HasColumnName("Business_Area_Name");
            entity.Property(e => e.BusinessCityId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Business_City_Id");
            entity.Property(e => e.BusinessCityName)
                .HasMaxLength(100)
                .HasColumnName("Business_City_Name");
            entity.Property(e => e.BusinessSubAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Business_SubArea_Id");
            entity.Property(e => e.BusinessSubAreaName)
                .HasMaxLength(100)
                .HasColumnName("Business_SubArea_Name");
            entity.Property(e => e.CategoryOfCustomers)
                .HasColumnType("int(11)")
                .HasColumnName("Category_of_Customers");
            entity.Property(e => e.Cell1).HasMaxLength(50);
            entity.Property(e => e.Cell2).HasMaxLength(50);
            entity.Property(e => e.Cell3).HasMaxLength(50);
            entity.Property(e => e.CentralizedClient)
                .HasMaxLength(7)
                .HasColumnName("Centralized_Client");
            entity.Property(e => e.ClientAlias)
                .HasMaxLength(50)
                .HasComment("(For Client Short Name)")
                .HasColumnName("Client_Alias");
            entity.Property(e => e.ClientIndustry)
                .HasMaxLength(200)
                .HasColumnName("Client_Industry");
            entity.Property(e => e.ClientSegment)
                .HasMaxLength(200)
                .HasColumnName("Client_Segment");
            entity.Property(e => e.ClientType)
                .HasMaxLength(200)
                .HasColumnName("Client_Type");
            entity.Property(e => e.ClntBranch)
                .HasMaxLength(50)
                .HasColumnName("clnt_branch");
            entity.Property(e => e.ClntName)
                .HasMaxLength(50)
                .HasColumnName("CLNT_NAME");
            entity.Property(e => e.ClntStatusCode)
                .HasMaxLength(10)
                .HasColumnName("CLNT_STATUS_CODE");
            entity.Property(e => e.CnicNo)
                .HasMaxLength(25)
                .HasColumnName("cnic_no");
            entity.Property(e => e.CommissionableMonth)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("commissionable_month");
            entity.Property(e => e.ConsumerIndustryTypecode)
                .HasMaxLength(20)
                .HasColumnName("consumer_industry_typecode");
            entity.Property(e => e.ConsumerIndustryTypename)
                .HasMaxLength(100)
                .HasColumnName("consumer_industry_typename");
            entity.Property(e => e.ContPerson1)
                .HasMaxLength(60)
                .HasColumnName("CONT_PERSON1");
            entity.Property(e => e.ContPerson2)
                .HasMaxLength(30)
                .HasColumnName("CONT_PERSON2");
            entity.Property(e => e.ContPerson3)
                .HasMaxLength(30)
                .HasColumnName("CONT_PERSON3");
            entity.Property(e => e.CourId)
                .HasMaxLength(5)
                .HasColumnName("Cour_id");
            entity.Property(e => e.Cp1Designation)
                .HasMaxLength(20)
                .HasColumnName("CP1_DESIGNATION");
            entity.Property(e => e.Cp2Designation)
                .HasMaxLength(20)
                .HasColumnName("CP2_DESIGNATION");
            entity.Property(e => e.Cp3Designation)
                .HasMaxLength(20)
                .HasColumnName("CP3_DESIGNATION");
            entity.Property(e => e.Createdby)
                .HasColumnType("int(11)")
                .HasColumnName("createdby");
            entity.Property(e => e.Createdon)
                .HasColumnType("int(11)")
                .HasColumnName("createdon");
            entity.Property(e => e.CreditLimit)
                .HasDefaultValueSql("'0'")
                .HasColumnName("Credit_Limit");
            entity.Property(e => e.CreditPeriod)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Credit_Period");
            entity.Property(e => e.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(e => e.Discount).HasColumnType("tinyint(3) unsigned");
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(10)
                .HasColumnName("Division_Code");
            entity.Property(e => e.Email).HasMaxLength(250);
            entity.Property(e => e.FaxNo)
                .HasMaxLength(15)
                .HasColumnName("Fax_No");
            entity.Property(e => e.FuelFactor)
                .HasDefaultValueSql("'0'")
                .HasColumnName("fuel_factor");
            entity.Property(e => e.Gender)
                .HasMaxLength(20)
                .HasComment("MALE/FEMALE");
            entity.Property(e => e.Gst)
                .HasDefaultValueSql("'0'")
                .HasColumnType("float unsigned")
                .HasColumnName("GST");
            entity.Property(e => e.GstNo)
                .HasMaxLength(20)
                .HasColumnName("GST_NO");
            entity.Property(e => e.HalfMonthBilling)
                .HasDefaultValueSql("'0'")
                .HasColumnType("tinyint(4)")
                .HasColumnName("half_month_billing");
            entity.Property(e => e.HandlingCharges)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("handling_charges");
            entity.Property(e => e.IndustryCode)
                .HasMaxLength(10)
                .HasColumnName("industry_code");
            entity.Property(e => e.Insurance)
                .HasDefaultValueSql("'0'")
                .HasColumnName("insurance");
            entity.Property(e => e.IsActive)
                .HasColumnType("int(1)")
                .HasColumnName("Is_Active");
            entity.Property(e => e.IsBranchDetail).HasColumnType("int(11)");
            entity.Property(e => e.IsCentralized)
                .HasColumnType("int(1)")
                .HasColumnName("Is_Centralized");
            entity.Property(e => e.IsCod)
                .HasColumnType("int(1)")
                .HasColumnName("Is_COD");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValueSql("'0'")
                .HasColumnName("Is_Deleted");
            entity.Property(e => e.IsExemptedGst)
                .HasMaxLength(10)
                .HasColumnName("Is_exempted_gst");
            entity.Property(e => e.IsMultipleInvoiceAllowed)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)")
                .HasColumnName("Is_multiple_invoice_allowed");
            entity.Property(e => e.IsNationwide)
                .HasColumnType("int(1)")
                .HasColumnName("Is_Nationwide");
            entity.Property(e => e.IsNgo)
                .HasMaxLength(10)
                .HasColumnName("Is_Ngo");
            entity.Property(e => e.IsParent)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)")
                .HasColumnName("Is_parent");
            entity.Property(e => e.IsPieceRate)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)");
            entity.Property(e => e.IsPrepaid)
                .HasDefaultValueSql("b'0'")
                .HasComment("Using for COD Retail Booking")
                .HasColumnType("bit(1)")
                .HasColumnName("is_prepaid");
            entity.Property(e => e.Logistic)
                .HasDefaultValueSql("'0'")
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("logistic");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.MinBillingAmount)
                .HasDefaultValueSql("'0'")
                .HasColumnName("Min_Billing_Amount");
            entity.Property(e => e.MinimumBilling)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("minimum_billing");
            entity.Property(e => e.NgoExpiryDate)
                .HasColumnType("datetime")
                .HasColumnName("NGO_Expiry_Date");
            entity.Property(e => e.NtnNo)
                .HasMaxLength(12)
                .HasColumnName("NTN_NO");
            entity.Property(e => e.ParentCode)
                .HasMaxLength(10)
                .HasColumnName("Parent_Code");
            entity.Property(e => e.ParentId)
                .HasColumnType("int(11)")
                .HasColumnName("Parent_ID");
            entity.Property(e => e.ParentName)
                .HasMaxLength(200)
                .HasColumnName("Parent_Name");
            entity.Property(e => e.PayWithoutPaymentReceived)
                .HasColumnType("bit(1)")
                .HasColumnName("Pay_Without_Payment_Received");
            entity.Property(e => e.PrepaidShipmentExemption)
                .HasColumnType("bit(1)")
                .HasColumnName("Prepaid_Shipment_Exemption");
            entity.Property(e => e.RecByComm)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("REC_BY_COMM");
            entity.Property(e => e.RecoverId)
                .HasMaxLength(5)
                .HasColumnName("Recover_id");
            entity.Property(e => e.RecoveryCity)
                .HasMaxLength(5)
                .HasColumnName("recovery_city");
            entity.Property(e => e.RefByComm)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("REF_BY_COMM");
            entity.Property(e => e.RefId)
                .HasMaxLength(5)
                .HasColumnName("Ref_id");
            entity.Property(e => e.Registered)
                .HasDefaultValueSql("'0'")
                .HasColumnType("tinyint(3) unsigned");
            entity.Property(e => e.RegisteredAddress)
                .HasMaxLength(500)
                .HasColumnName("Registered_Address");
            entity.Property(e => e.RegisteredAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Registered_Area_Id");
            entity.Property(e => e.RegisteredAreaName)
                .HasMaxLength(100)
                .HasColumnName("Registered_Area_Name");
            entity.Property(e => e.RegisteredCityId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Registered_City_Id");
            entity.Property(e => e.RegisteredCityName)
                .HasMaxLength(100)
                .HasColumnName("Registered_City_Name");
            entity.Property(e => e.RegisteredSubAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Registered_SubArea_Id");
            entity.Property(e => e.RegisteredSubAreaName)
                .HasMaxLength(100)
                .HasColumnName("Registered_SubArea_Name");
            entity.Property(e => e.ReturnAmount)
                .HasDefaultValueSql("b'0'")
                .HasComment("using for COD booking")
                .HasColumnType("bit(1)")
                .HasColumnName("return_amount");
            entity.Property(e => e.SalByComm)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("SAL_BY_COMM");
            entity.Property(e => e.SaleId)
                .HasMaxLength(50)
                .HasColumnName("Sale_id");
            entity.Property(e => e.SecurityDepositAmount)
                .HasPrecision(10)
                .HasDefaultValueSql("'0'")
                .HasColumnName("security_deposit_amount");
            entity.Property(e => e.SegmentCode)
                .HasMaxLength(10)
                .HasColumnName("segment_code");
            entity.Property(e => e.ShippingAddress)
                .HasMaxLength(500)
                .HasColumnName("Shipping_Address");
            entity.Property(e => e.ShippingAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Shipping_Area_Id");
            entity.Property(e => e.ShippingAreaName)
                .HasMaxLength(100)
                .HasColumnName("Shipping_Area_Name");
            entity.Property(e => e.ShippingCityId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Shipping_City_Id");
            entity.Property(e => e.ShippingCityName)
                .HasMaxLength(100)
                .HasColumnName("Shipping_City_Name");
            entity.Property(e => e.ShippingSubAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Shipping_SubArea_Id");
            entity.Property(e => e.ShippingSubAreaName)
                .HasMaxLength(100)
                .HasColumnName("Shipping_SubArea_Name");
            entity.Property(e => e.Sla)
                .HasColumnType("int(11)")
                .HasColumnName("SLA");
            entity.Property(e => e.TaxCategory)
                .HasMaxLength(30)
                .HasColumnName("tax_category");
            entity.Property(e => e.TransmissionFlag).HasColumnName("Transmission_flag");
            entity.Property(e => e.Updatedby)
                .HasColumnType("int(11)")
                .HasColumnName("updatedby");
            entity.Property(e => e.Updatedon)
                .HasColumnType("int(11)")
                .HasColumnName("updatedon");
            entity.Property(e => e.UserId)
                .HasMaxLength(5)
                .HasColumnName("user_id");
            entity.Property(e => e.VendorPickupCharges)
                .HasColumnType("float(10,3)")
                .HasColumnName("vendor_pickup_charges");
        });

        modelBuilder.Entity<LssRefClientBranch>(entity =>
        {
            entity.HasKey(e => new { e.ClientId, e.CityId, e.BranchCode })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0 });

            entity
                .ToTable("lss_ref_client_branches")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.BranchId, "Branch_ID");

            entity.Property(e => e.ClientId)
                .HasMaxLength(7)
                .HasColumnName("Client_ID");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("City_ID");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .HasColumnName("Branch_code");
            entity.Property(e => e.BranchAddress)
                .HasMaxLength(400)
                .HasColumnName("Branch_Address");
            entity.Property(e => e.BranchId)
                .ValueGeneratedOnAdd()
                .HasColumnType("int(11)")
                .HasColumnName("Branch_ID");
            entity.Property(e => e.BranchName)
                .HasMaxLength(200)
                .HasColumnName("Branch_Name");
            entity.Property(e => e.SystemDateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("System_DateTime");
        });

        modelBuilder.Entity<LssRefClientCentral>(entity =>
        {
            entity.HasKey(e => new { e.ClientId, e.CityId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("lss_ref_client_central")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.CentralId, "Index_2");

            entity.Property(e => e.ClientId)
                .HasMaxLength(6)
                .HasColumnName("client_id");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("city_id");
            entity.Property(e => e.CentralId).HasColumnName("central_id");
            entity.Property(e => e.SystemDateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("System_DateTime");
        });

        modelBuilder.Entity<LssRefClientCentralName>(entity =>
        {
            entity.HasKey(e => e.CentralId).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_client_central_name")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.CentralId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("central_id");
            entity.Property(e => e.CentralName)
                .HasMaxLength(100)
                .HasColumnName("central_name");
            entity.Property(e => e.SystemDateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("System_DateTime");
        });

        modelBuilder.Entity<LssRefClientCopy>(entity =>
        {
            entity.HasKey(e => new { e.ClntId, e.CityId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("lss_ref_client_copy")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => new { e.CityId, e.RecoveryCity, e.Lut }, "Index_3");

            entity.Property(e => e.ClntId)
                .HasMaxLength(7)
                .HasColumnName("CLNT_ID");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("City_id");
            entity.Property(e => e.AccTransferDate).HasColumnName("acc_transfer_date");
            entity.Property(e => e.AccountClosingDate)
                .HasColumnType("datetime")
                .HasColumnName("Account_Closing_Date");
            entity.Property(e => e.AccountOpenDate)
                .HasColumnType("datetime")
                .HasColumnName("Account_Open_Date");
            entity.Property(e => e.AccoutType)
                .HasMaxLength(150)
                .HasColumnName("Accout_Type");
            entity.Property(e => e.AcntCloseDate).HasColumnName("ACNT_CLOSE_DATE");
            entity.Property(e => e.AcntOpenDate).HasColumnName("ACNT_OPEN_DATE");
            entity.Property(e => e.Activity)
                .HasComment("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("activity");
            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.AgreementEndDate)
                .HasColumnType("datetime")
                .HasColumnName("Agreement_End_Date");
            entity.Property(e => e.AgreementStartDate)
                .HasColumnType("datetime")
                .HasColumnName("Agreement_Start_Date");
            entity.Property(e => e.AutoSettlement)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)")
                .HasColumnName("auto_settlement");
            entity.Property(e => e.BillingCycleDays)
                .HasDefaultValueSql("'30'")
                .HasColumnType("int(11)")
                .HasColumnName("Billing_cycle_days");
            entity.Property(e => e.BusinessAddress)
                .HasMaxLength(500)
                .HasColumnName("Business_Address");
            entity.Property(e => e.BusinessAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Business_Area_Id");
            entity.Property(e => e.BusinessAreaName)
                .HasMaxLength(100)
                .HasColumnName("Business_Area_Name");
            entity.Property(e => e.BusinessCityId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Business_City_Id");
            entity.Property(e => e.BusinessCityName)
                .HasMaxLength(100)
                .HasColumnName("Business_City_Name");
            entity.Property(e => e.BusinessSubAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Business_SubArea_Id");
            entity.Property(e => e.BusinessSubAreaName)
                .HasMaxLength(100)
                .HasColumnName("Business_SubArea_Name");
            entity.Property(e => e.CategoryOfCustomers)
                .HasColumnType("int(11)")
                .HasColumnName("Category_of_Customers");
            entity.Property(e => e.Cell1).HasMaxLength(50);
            entity.Property(e => e.Cell2).HasMaxLength(50);
            entity.Property(e => e.Cell3).HasMaxLength(50);
            entity.Property(e => e.CentralizedClient)
                .HasMaxLength(7)
                .HasColumnName("Centralized_Client");
            entity.Property(e => e.ClientAlias)
                .HasMaxLength(50)
                .HasComment("(For Client Short Name)")
                .HasColumnName("Client_Alias");
            entity.Property(e => e.ClientIndustry)
                .HasMaxLength(200)
                .HasColumnName("Client_Industry");
            entity.Property(e => e.ClientSegment)
                .HasMaxLength(200)
                .HasColumnName("Client_Segment");
            entity.Property(e => e.ClientType)
                .HasMaxLength(200)
                .HasColumnName("Client_Type");
            entity.Property(e => e.ClntBranch)
                .HasMaxLength(50)
                .HasColumnName("clnt_branch");
            entity.Property(e => e.ClntName)
                .HasMaxLength(50)
                .HasColumnName("CLNT_NAME");
            entity.Property(e => e.ClntStatusCode)
                .HasMaxLength(10)
                .HasColumnName("CLNT_STATUS_CODE");
            entity.Property(e => e.CnicNo)
                .HasMaxLength(25)
                .HasColumnName("cnic_no");
            entity.Property(e => e.CommissionableMonth)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("commissionable_month");
            entity.Property(e => e.ConsumerIndustryTypecode)
                .HasMaxLength(20)
                .HasColumnName("consumer_industry_typecode");
            entity.Property(e => e.ConsumerIndustryTypename)
                .HasMaxLength(100)
                .HasColumnName("consumer_industry_typename");
            entity.Property(e => e.ContPerson1)
                .HasMaxLength(60)
                .HasColumnName("CONT_PERSON1");
            entity.Property(e => e.ContPerson2)
                .HasMaxLength(30)
                .HasColumnName("CONT_PERSON2");
            entity.Property(e => e.ContPerson3)
                .HasMaxLength(30)
                .HasColumnName("CONT_PERSON3");
            entity.Property(e => e.CourId)
                .HasMaxLength(5)
                .HasColumnName("Cour_id");
            entity.Property(e => e.Cp1Designation)
                .HasMaxLength(20)
                .HasColumnName("CP1_DESIGNATION");
            entity.Property(e => e.Cp2Designation)
                .HasMaxLength(20)
                .HasColumnName("CP2_DESIGNATION");
            entity.Property(e => e.Cp3Designation)
                .HasMaxLength(20)
                .HasColumnName("CP3_DESIGNATION");
            entity.Property(e => e.Createdby)
                .HasColumnType("int(11)")
                .HasColumnName("createdby");
            entity.Property(e => e.Createdon)
                .HasColumnType("int(11)")
                .HasColumnName("createdon");
            entity.Property(e => e.CreditLimit)
                .HasDefaultValueSql("'0'")
                .HasColumnName("Credit_Limit");
            entity.Property(e => e.CreditPeriod)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Credit_Period");
            entity.Property(e => e.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(e => e.Discount).HasColumnType("tinyint(3) unsigned");
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(10)
                .HasColumnName("Division_Code");
            entity.Property(e => e.Email).HasMaxLength(250);
            entity.Property(e => e.FaxNo)
                .HasMaxLength(15)
                .HasColumnName("Fax_No");
            entity.Property(e => e.FuelFactor)
                .HasDefaultValueSql("'0'")
                .HasColumnName("fuel_factor");
            entity.Property(e => e.Gender)
                .HasMaxLength(20)
                .HasComment("MALE/FEMALE");
            entity.Property(e => e.Gst)
                .HasDefaultValueSql("'0'")
                .HasColumnType("float unsigned")
                .HasColumnName("GST");
            entity.Property(e => e.GstNo)
                .HasMaxLength(20)
                .HasColumnName("GST_NO");
            entity.Property(e => e.HalfMonthBilling)
                .HasDefaultValueSql("'0'")
                .HasColumnType("tinyint(4)")
                .HasColumnName("half_month_billing");
            entity.Property(e => e.HandlingCharges)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("handling_charges");
            entity.Property(e => e.IndustryCode)
                .HasMaxLength(10)
                .HasColumnName("industry_code");
            entity.Property(e => e.Insurance)
                .HasDefaultValueSql("'0'")
                .HasColumnName("insurance");
            entity.Property(e => e.IsActive)
                .HasColumnType("int(1)")
                .HasColumnName("Is_Active");
            entity.Property(e => e.IsBranchDetail).HasColumnType("int(11)");
            entity.Property(e => e.IsCentralized)
                .HasColumnType("int(1)")
                .HasColumnName("Is_Centralized");
            entity.Property(e => e.IsCod)
                .HasColumnType("int(1)")
                .HasColumnName("Is_COD");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValueSql("'0'")
                .HasColumnName("Is_Deleted");
            entity.Property(e => e.IsExemptedGst)
                .HasMaxLength(10)
                .HasColumnName("Is_exempted_gst");
            entity.Property(e => e.IsMultipleInvoiceAllowed)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)")
                .HasColumnName("Is_multiple_invoice_allowed");
            entity.Property(e => e.IsNationwide)
                .HasColumnType("int(1)")
                .HasColumnName("Is_Nationwide");
            entity.Property(e => e.IsNgo)
                .HasMaxLength(10)
                .HasColumnName("Is_Ngo");
            entity.Property(e => e.IsParent)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)")
                .HasColumnName("Is_parent");
            entity.Property(e => e.IsPieceRate)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)");
            entity.Property(e => e.IsPrepaid)
                .HasDefaultValueSql("b'0'")
                .HasComment("Using for COD Retail Booking")
                .HasColumnType("bit(1)")
                .HasColumnName("is_prepaid");
            entity.Property(e => e.Logistic)
                .HasDefaultValueSql("'0'")
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("logistic");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.MinBillingAmount)
                .HasDefaultValueSql("'0'")
                .HasColumnName("Min_Billing_Amount");
            entity.Property(e => e.MinimumBilling)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("minimum_billing");
            entity.Property(e => e.NgoExpiryDate)
                .HasColumnType("datetime")
                .HasColumnName("NGO_Expiry_Date");
            entity.Property(e => e.NtnNo)
                .HasMaxLength(12)
                .HasColumnName("NTN_NO");
            entity.Property(e => e.ParentCode)
                .HasMaxLength(10)
                .HasColumnName("Parent_Code");
            entity.Property(e => e.ParentId)
                .HasColumnType("int(11)")
                .HasColumnName("Parent_ID");
            entity.Property(e => e.ParentName)
                .HasMaxLength(200)
                .HasColumnName("Parent_Name");
            entity.Property(e => e.PayWithoutPaymentReceived)
                .HasColumnType("bit(1)")
                .HasColumnName("Pay_Without_Payment_Received");
            entity.Property(e => e.PrepaidShipmentExemption)
                .HasColumnType("bit(1)")
                .HasColumnName("Prepaid_Shipment_Exemption");
            entity.Property(e => e.RecByComm)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("REC_BY_COMM");
            entity.Property(e => e.RecoverId)
                .HasMaxLength(5)
                .HasColumnName("Recover_id");
            entity.Property(e => e.RecoveryCity)
                .HasMaxLength(5)
                .HasColumnName("recovery_city");
            entity.Property(e => e.RefByComm)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("REF_BY_COMM");
            entity.Property(e => e.RefId)
                .HasMaxLength(5)
                .HasColumnName("Ref_id");
            entity.Property(e => e.Registered)
                .HasDefaultValueSql("'0'")
                .HasColumnType("tinyint(3) unsigned");
            entity.Property(e => e.RegisteredAddress)
                .HasMaxLength(500)
                .HasColumnName("Registered_Address");
            entity.Property(e => e.RegisteredAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Registered_Area_Id");
            entity.Property(e => e.RegisteredAreaName)
                .HasMaxLength(100)
                .HasColumnName("Registered_Area_Name");
            entity.Property(e => e.RegisteredCityId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Registered_City_Id");
            entity.Property(e => e.RegisteredCityName)
                .HasMaxLength(100)
                .HasColumnName("Registered_City_Name");
            entity.Property(e => e.RegisteredSubAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Registered_SubArea_Id");
            entity.Property(e => e.RegisteredSubAreaName)
                .HasMaxLength(100)
                .HasColumnName("Registered_SubArea_Name");
            entity.Property(e => e.ReturnAmount)
                .HasDefaultValueSql("b'0'")
                .HasComment("using for COD booking")
                .HasColumnType("bit(1)")
                .HasColumnName("return_amount");
            entity.Property(e => e.SalByComm)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("SAL_BY_COMM");
            entity.Property(e => e.SaleId)
                .HasMaxLength(50)
                .HasColumnName("Sale_id");
            entity.Property(e => e.SecurityDepositAmount)
                .HasPrecision(10)
                .HasDefaultValueSql("'0'")
                .HasColumnName("security_deposit_amount");
            entity.Property(e => e.SegmentCode)
                .HasMaxLength(10)
                .HasColumnName("segment_code");
            entity.Property(e => e.ShippingAddress)
                .HasMaxLength(500)
                .HasColumnName("Shipping_Address");
            entity.Property(e => e.ShippingAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Shipping_Area_Id");
            entity.Property(e => e.ShippingAreaName)
                .HasMaxLength(100)
                .HasColumnName("Shipping_Area_Name");
            entity.Property(e => e.ShippingCityId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Shipping_City_Id");
            entity.Property(e => e.ShippingCityName)
                .HasMaxLength(100)
                .HasColumnName("Shipping_City_Name");
            entity.Property(e => e.ShippingSubAreaId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Shipping_SubArea_Id");
            entity.Property(e => e.ShippingSubAreaName)
                .HasMaxLength(100)
                .HasColumnName("Shipping_SubArea_Name");
            entity.Property(e => e.Sla)
                .HasColumnType("int(11)")
                .HasColumnName("SLA");
            entity.Property(e => e.TaxCategory)
                .HasMaxLength(30)
                .HasColumnName("tax_category");
            entity.Property(e => e.TransmissionFlag).HasColumnName("Transmission_flag");
            entity.Property(e => e.Updatedby)
                .HasColumnType("int(11)")
                .HasColumnName("updatedby");
            entity.Property(e => e.Updatedon)
                .HasColumnType("int(11)")
                .HasColumnName("updatedon");
            entity.Property(e => e.UserId)
                .HasMaxLength(5)
                .HasColumnName("user_id");
            entity.Property(e => e.VendorPickupCharges)
                .HasColumnType("float(10,3)")
                .HasColumnName("vendor_pickup_charges");
        });

        modelBuilder.Entity<LssRefClientParent>(entity =>
        {
            entity.HasKey(e => e.ParentCode).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_client_parent")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.ParentId, "Parent_ID");

            entity.Property(e => e.ParentCode)
                .HasMaxLength(10)
                .HasColumnName("Parent_Code");
            entity.Property(e => e.ParentId)
                .ValueGeneratedOnAdd()
                .HasColumnType("int(11)")
                .HasColumnName("Parent_ID");
            entity.Property(e => e.ParentName)
                .HasMaxLength(200)
                .HasColumnName("Parent_Name");
            entity.Property(e => e.SystemDateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("System_DateTime");
        });

        modelBuilder.Entity<LssRefClientValidation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("lss_ref_client_validation");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.BankAcNo)
                .HasMaxLength(50)
                .HasDefaultValueSql("'0'")
                .HasColumnName("bank_ac_no");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("cell_no");
            entity.Property(e => e.ClientId)
                .HasMaxLength(10)
                .HasColumnName("client_id");
            entity.Property(e => e.Cnic)
                .HasMaxLength(20)
                .HasColumnName("cnic");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_date");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.IbanNo)
                .HasMaxLength(30)
                .HasColumnName("iban_no");
            entity.Property(e => e.Ntn)
                .HasMaxLength(15)
                .HasColumnName("NTN");
        });

        modelBuilder.Entity<LssRefConsumerIndustry>(entity =>
        {
            entity.HasKey(e => e.IndustryCode).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_consumer_industry")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.IndustryId, "industry_id");

            entity.Property(e => e.IndustryCode)
                .HasMaxLength(10)
                .HasColumnName("industry_code");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.IndustryId)
                .ValueGeneratedOnAdd()
                .HasColumnType("int(11)")
                .HasColumnName("industry_id");
            entity.Property(e => e.IndustryName)
                .HasMaxLength(200)
                .HasColumnName("industry_name");
            entity.Property(e => e.IsActive)
                .HasColumnType("int(11)")
                .HasColumnName("is_active");
            entity.Property(e => e.SegmentCode)
                .HasMaxLength(10)
                .HasColumnName("Segment_code");
            entity.Property(e => e.SegmentName)
                .HasMaxLength(200)
                .HasColumnName("Segment_name");
        });

        modelBuilder.Entity<LssRefConsumerIndustryType>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_consumer_industry_type")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.TypeId)
                .HasColumnType("int(11)")
                .HasColumnName("type_id");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(20)
                .HasColumnName("created_by")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_on");
            entity.Property(e => e.IndustryCode)
                .HasMaxLength(20)
                .HasColumnName("industry_code")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.IndustryDefinition)
                .HasMaxLength(500)
                .HasColumnName("industry_Definition")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.IndustryTypename)
                .HasMaxLength(100)
                .HasColumnName("industry_typename")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
        });

        modelBuilder.Entity<LssRefConsumerSegment>(entity =>
        {
            entity.HasKey(e => e.SegmentCode).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_consumer_segment")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.SegmentId, "segment_id");

            entity.Property(e => e.SegmentCode)
                .HasMaxLength(10)
                .HasColumnName("segment_code");
            entity.Property(e => e.CreateBy)
                .HasColumnType("int(11)")
                .HasColumnName("create_by");
            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasColumnName("created_on");
            entity.Property(e => e.IndustryCode)
                .HasMaxLength(20)
                .HasColumnName("industry_code");
            entity.Property(e => e.IsActive)
                .HasColumnType("int(11)")
                .HasColumnName("is_active");
            entity.Property(e => e.SegmentId)
                .ValueGeneratedOnAdd()
                .HasColumnType("int(11)")
                .HasColumnName("segment_id");
            entity.Property(e => e.SegmentName)
                .HasMaxLength(200)
                .HasColumnName("segment_name");
        });

        modelBuilder.Entity<LssRefConsumerType>(entity =>
        {
            entity.HasKey(e => e.CTypeCode).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_consumer_type")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.CTypeId, "c_sector_id");

            entity.Property(e => e.CTypeCode)
                .HasMaxLength(10)
                .HasColumnName("c_type_code");
            entity.Property(e => e.CCreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("c_created_by");
            entity.Property(e => e.CCreatedOn)
                .HasColumnType("datetime")
                .HasColumnName("c_created_on");
            entity.Property(e => e.CTypeId)
                .ValueGeneratedOnAdd()
                .HasColumnType("int(11)")
                .HasColumnName("c_type_id");
            entity.Property(e => e.CTypeName)
                .HasMaxLength(100)
                .HasColumnName("c_type_name");
            entity.Property(e => e.IsActive)
                .HasColumnType("int(11)")
                .HasColumnName("is_active");
        });

        modelBuilder.Entity<LssRefContactsType>(entity =>
        {
            entity.HasKey(e => new { e.PocCategory, e.PocType })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("lss_ref_contacts_type");

            entity.HasIndex(e => e.PocTypeId, "Poc_Type_ID");

            entity.Property(e => e.PocCategory)
                .HasMaxLength(100)
                .HasColumnName("Poc_Category");
            entity.Property(e => e.PocType)
                .HasMaxLength(100)
                .HasColumnName("Poc_Type");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("Created_by");
            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasColumnName("Created_on");
            entity.Property(e => e.PocTypeId)
                .ValueGeneratedOnAdd()
                .HasColumnType("int(11)")
                .HasColumnName("Poc_Type_ID");
            entity.Property(e => e.Status)
                .HasColumnType("int(1)")
                .HasColumnName("status");
        });

        modelBuilder.Entity<LssRefDivision>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_division")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(10)
                .HasComment("Express / GiftWifts/Intl")
                .HasColumnName("Division_code");
            entity.Property(e => e.DivisionName)
                .HasMaxLength(50)
                .HasColumnName("Division_Name");
            entity.Property(e => e.IsDelete)
                .HasColumnType("bit(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.SortOrder)
                .HasColumnType("int(11)")
                .HasColumnName("sort_order");
            entity.Property(e => e.SystemDateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("System_DateTime");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updated_by");
        });

        modelBuilder.Entity<LssRefFuelChargesEcom>(entity =>
        {
            entity.HasKey(e => e.FuelChargesId).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_fuel_charges_ecom")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.FuelChargesId).HasColumnType("int(11)");
            entity.Property(e => e.Activity)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("activity");
            entity.Property(e => e.Baseprice)
                .HasPrecision(7, 2)
                .HasColumnName("baseprice");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("city_id");
            entity.Property(e => e.ClientId)
                .HasMaxLength(6)
                .HasColumnName("client_id");
            entity.Property(e => e.CorporateTariffId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Corporate_tariff_id");
            entity.Property(e => e.EffectiveDateFrom).HasColumnName("effective_date_from");
            entity.Property(e => e.EffectiveDateTo).HasColumnName("effective_date_to");
            entity.Property(e => e.FuelType)
                .HasColumnType("int(10)")
                .HasColumnName("fuelType");
            entity.Property(e => e.Fuelprice)
                .HasPrecision(7, 2)
                .HasColumnName("fuelprice");
            entity.Property(e => e.IsDelete)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.IsPush)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(3)")
                .HasColumnName("Is_push");
            entity.Property(e => e.Lut).HasColumnName("lut");
        });

        modelBuilder.Entity<LssRefFuelChargesEcomCopy>(entity =>
        {
            entity.HasKey(e => e.FuelChargesId).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_fuel_charges_ecom_copy")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.FuelChargesId).HasColumnType("int(11)");
            entity.Property(e => e.Activity)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("activity");
            entity.Property(e => e.Baseprice)
                .HasPrecision(7, 2)
                .HasColumnName("baseprice");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("city_id");
            entity.Property(e => e.ClientId)
                .HasMaxLength(6)
                .HasColumnName("client_id");
            entity.Property(e => e.CorporateTariffId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Corporate_tariff_id");
            entity.Property(e => e.EffectiveDateFrom).HasColumnName("effective_date_from");
            entity.Property(e => e.EffectiveDateTo).HasColumnName("effective_date_to");
            entity.Property(e => e.FuelType)
                .HasColumnType("int(10)")
                .HasColumnName("fuelType");
            entity.Property(e => e.Fuelprice)
                .HasPrecision(7, 2)
                .HasColumnName("fuelprice");
            entity.Property(e => e.IsDelete)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.IsPush)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(3)")
                .HasColumnName("Is_push");
            entity.Property(e => e.Lut).HasColumnName("lut");
        });

        modelBuilder.Entity<LssRefFuelType>(entity =>
        {
            entity.HasKey(e => e.Fueltype).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_fuel_type")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.Fueltype)
                .ValueGeneratedNever()
                .HasColumnType("int(10) unsigned")
                .HasColumnName("fueltype");
            entity.Property(e => e.Desc)
                .HasMaxLength(45)
                .HasColumnName("desc");
            entity.Property(e => e.Fuelfactor)
                .HasPrecision(5, 2)
                .HasColumnName("fuelfactor");
            entity.Property(e => e.SystemDateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("System_DateTime");
        });

        modelBuilder.Entity<LssRefInsuranceDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("lss_ref_insurance_details");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.FromAmount).HasColumnName("from_amount");
            entity.Property(e => e.InsuranceRateType)
                .HasMaxLength(20)
                .HasColumnName("insurance_rate_type");
            entity.Property(e => e.LssRefInsuranceMasterId)
                .HasColumnType("int(11)")
                .HasColumnName("lss_ref_insurance_master_id");
            entity.Property(e => e.Rate).HasColumnName("rate");
            entity.Property(e => e.ToAmount).HasColumnName("to_amount");
        });

        modelBuilder.Entity<LssRefInsuranceMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("lss_ref_insurance_master");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.ApplicableDate).HasColumnName("applicable_date");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("city_id");
            entity.Property(e => e.ClientId)
                .HasMaxLength(11)
                .HasColumnName("client_id");
            entity.Property(e => e.InsuranceAboveRate).HasColumnName("insurance_above_rate");
            entity.Property(e => e.InsuranceAboveType)
                .HasMaxLength(20)
                .HasColumnName("insurance_above_type");
            entity.Property(e => e.InsuranceEnable)
                .HasDefaultValueSql("'0'")
                .HasColumnType("tinyint(4)")
                .HasColumnName("insurance_enable");
            entity.Property(e => e.InsuranceType)
                .HasMaxLength(20)
                .HasColumnName("insurance_type");
        });

        modelBuilder.Entity<LssRefPackage>(entity =>
        {
            entity.HasKey(e => e.PackageCode).HasName("PRIMARY");

            entity.ToTable("lss_ref_packages");

            entity.HasIndex(e => e.PackageId, "Package_ID");

            entity.Property(e => e.PackageCode).HasMaxLength(10);
            entity.Property(e => e.CreateBy).HasColumnType("int(11)");
            entity.Property(e => e.CreateOn).HasColumnType("datetime");
            entity.Property(e => e.PackageHeight).HasColumnType("int(11)");
            entity.Property(e => e.PackageId)
                .ValueGeneratedOnAdd()
                .HasColumnType("int(6)")
                .HasColumnName("Package_ID");
            entity.Property(e => e.PackageLength).HasColumnType("int(11)");
            entity.Property(e => e.PackageName).HasMaxLength(100);
            entity.Property(e => e.PackageWidth).HasColumnType("int(11)");
            entity.Property(e => e.Status).HasMaxLength(10);
            entity.Property(e => e.SystemDateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("System_DateTime");
            entity.Property(e => e.UpdateBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdateOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<LssRefProductDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_product_detail")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.GstFlag)
                .HasMaxLength(1)
                .HasColumnName("gst_flag");
            entity.Property(e => e.GstPer).HasColumnName("GST_PER");
            entity.Property(e => e.IsDelete)
                .HasColumnType("bit(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.MasterProduct)
                .HasMaxLength(10)
                .HasColumnName("master_product");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(10)
                .HasColumnName("product_code");
            entity.Property(e => e.ProductName)
                .HasMaxLength(50)
                .HasColumnName("product_name");
            entity.Property(e => e.ProvinceCode)
                .HasMaxLength(20)
                .HasColumnName("province_code");
            entity.Property(e => e.SortOrder)
                .HasColumnType("int(11)")
                .HasColumnName("sort_order");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updated_by");
        });

        modelBuilder.Entity<LssRefProductMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_product_master")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(10)
                .HasComment("Express / GiftWifts/Intl \r\nFK-  (lss.ref_division")
                .HasColumnName("Division_code");
            entity.Property(e => e.IsDelete)
                .HasColumnType("bit(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.ProductMaster)
                .HasMaxLength(10)
                .HasComment("Express/ OLE/INTL/GIFTWIFTS")
                .HasColumnName("product_master");
            entity.Property(e => e.ProductName)
                .HasMaxLength(50)
                .HasColumnName("product_name");
            entity.Property(e => e.SortOrder)
                .HasColumnType("int(11)")
                .HasColumnName("sort_order");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updated_by");
        });

        modelBuilder.Entity<LssRefRateMatrixCorporate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_rate_matrix_corporate")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => new { e.ClientId, e.OrgnCityId }, "Client_id_4");

            entity.HasIndex(e => e.DateModified, "Index_6");

            entity.HasIndex(e => new { e.OrgnCityId, e.DivisionCode, e.ProductCode, e.ServiceCode, e.ServiceCategoryCode, e.ClientId, e.RatingZone, e.FromWeight, e.ToWeight }, "Indx6");

            entity.HasIndex(e => new { e.ClientId, e.OrgnCityId, e.DivisionCode, e.ProductCode, e.ServiceCode, e.ServiceCategoryCode, e.RatingZone }, "indx1");

            entity.HasIndex(e => e.RateType, "rateTypIndx");

            entity.Property(e => e.Id)
                .HasComment("Auto Generate-PK")
                .HasColumnType("int(11)");
            entity.Property(e => e.ActualAddTerrif).HasColumnName("Actual_add_terrif");
            entity.Property(e => e.ActualTerrif).HasColumnName("Actual_terrif");
            entity.Property(e => e.AddCharges)
                .HasComment("30")
                .HasColumnName("add_charges");
            entity.Property(e => e.AddWeight)
                .HasComment("500")
                .HasColumnName("add_weight");
            entity.Property(e => e.ApplicableDate).HasColumnName("applicable_date");
            entity.Property(e => e.BaseLineAddTerrif).HasColumnName("Base_Line_add_terrif");
            entity.Property(e => e.BaseLineTerrif).HasColumnName("Base_Line_terrif");
            entity.Property(e => e.CalculationType)
                .HasMaxLength(10)
                .HasComment("Weight/item/pieces")
                .HasColumnName("calculation_type");
            entity.Property(e => e.ClientId)
                .HasMaxLength(7)
                .HasColumnName("Client_id");
            entity.Property(e => e.CorporateTariffId)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("Corporate_tariff_id");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.Currency).HasMaxLength(30);
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(10)
                .HasComment("LEOPARDS EXPRESS")
                .HasColumnName("Division_code");
            entity.Property(e => e.EcommId)
                .HasColumnType("bigint(20)")
                .HasColumnName("ecomm_id");
            entity.Property(e => e.FromWeight)
                .HasComment("1")
                .HasColumnName("from_weight");
            entity.Property(e => e.IsDelete)
                .HasColumnType("bit(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.IsUpdate)
                .HasColumnType("bit(1)")
                .HasColumnName("is_update");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.OrgnCityId)
                .HasMaxLength(5)
                .HasColumnName("Orgn_City_ID");
            entity.Property(e => e.OtherCharges)
                .HasComment("Optional")
                .HasColumnName("Other_charges");
            entity.Property(e => e.PaymentType)
                .HasMaxLength(10)
                .HasColumnName("Payment_Type");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(10)
                .HasComment("Express/ OLE/INTL/GIFTWIFTS")
                .HasColumnName("product_code");
            entity.Property(e => e.RateType)
                .HasMaxLength(25)
                .HasComment("Discounted/Customized");
            entity.Property(e => e.RateTypeValue).HasComment("10% or 60");
            entity.Property(e => e.RatingZone)
                .HasMaxLength(50)
                .HasComment("W/S/D or any other can add")
                .HasColumnName("rating_zone");
            entity.Property(e => e.ReturnChargesType).HasMaxLength(100);
            entity.Property(e => e.ReturnRate).HasColumnName("return_rate");
            entity.Property(e => e.ServiceCategoryCode)
                .HasMaxLength(10)
                .HasComment("overnight/MTD-5KG/YELLOWBOX-5")
                .HasColumnName("service_category_code");
            entity.Property(e => e.ServiceCode)
                .HasMaxLength(10)
                .HasComment("OverNight/DTN/")
                .HasColumnName("service_code");
            entity.Property(e => e.ShipmentCodeId)
                .HasColumnType("int(11)")
                .HasColumnName("Shipment_code_id");
            entity.Property(e => e.StandardAddTerrif).HasColumnName("Standard_add_terrif");
            entity.Property(e => e.StandardTerrif).HasColumnName("Standard_terrif");
            entity.Property(e => e.SystemDateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("System_DateTime");
            entity.Property(e => e.Tag).HasMaxLength(10);
            entity.Property(e => e.TariffId)
                .HasColumnType("int(15)")
                .HasColumnName("tariff_id");
            entity.Property(e => e.TariffYear)
                .HasMaxLength(100)
                .HasColumnName("Tariff_Year");
            entity.Property(e => e.TarrifRate)
                .HasComment("50")
                .HasColumnName("tarrif_rate");
            entity.Property(e => e.TerrifType)
                .HasMaxLength(50)
                .HasColumnName("Terrif_Type");
            entity.Property(e => e.ToWeight)
                .HasComment("500")
                .HasColumnName("to_weight");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updated_by");
            entity.Property(e => e.Updatedon)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(10)")
                .HasColumnName("updatedon");
            entity.Property(e => e.WeightType)
                .HasMaxLength(10)
                .HasComment("Gram/KG/")
                .HasColumnName("weight_type");
            entity.Property(e => e.WithGst)
                .HasColumnType("bit(1)")
                .HasColumnName("With_Gst");
            entity.Property(e => e.ZoneCityId)
                .HasComment("CityID for Zone Name")
                .HasColumnType("int(11)")
                .HasColumnName("Zone_City_ID");
            entity.Property(e => e.ZoneName)
                .HasMaxLength(30)
                .HasColumnName("Zone_Name");
            entity.Property(e => e.ZoneTypeId).HasColumnType("int(10)");
            entity.Property(e => e.ZoneTypeName).HasMaxLength(100);
        });

        modelBuilder.Entity<LssRefRateMatrixCorporateAudittrail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_rate_matrix_corporate_audittrail")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => new { e.ClientId, e.OrgnCityId }, "Client_id_4");

            entity.HasIndex(e => new { e.OrgnCityId, e.DivisionCode, e.ProductCode, e.ServiceCode, e.ServiceCategoryCode, e.ClientId, e.RatingZone, e.FromWeight, e.ToWeight }, "Indx6");

            entity.HasIndex(e => new { e.ClientId, e.OrgnCityId, e.DivisionCode, e.ProductCode, e.ServiceCode, e.ServiceCategoryCode, e.RatingZone }, "indx1");

            entity.Property(e => e.Id)
                .HasComment("Auto Generate-PK")
                .HasColumnType("int(11)");
            entity.Property(e => e.ActualAddTerrif).HasColumnName("Actual_add_terrif");
            entity.Property(e => e.ActualTerrif).HasColumnName("Actual_terrif");
            entity.Property(e => e.AddCharges)
                .HasComment("30")
                .HasColumnName("add_charges");
            entity.Property(e => e.AddWeight)
                .HasComment("500")
                .HasColumnName("add_weight");
            entity.Property(e => e.ApplicableDate).HasColumnName("applicable_date");
            entity.Property(e => e.BaseLineAddTerrif).HasColumnName("Base_Line_add_terrif");
            entity.Property(e => e.BaseLineTerrif).HasColumnName("Base_Line_terrif");
            entity.Property(e => e.CalculationType)
                .HasMaxLength(10)
                .HasComment("Weight/item/pieces")
                .HasColumnName("calculation_type");
            entity.Property(e => e.ClientId)
                .HasMaxLength(7)
                .HasColumnName("Client_id");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.Currency).HasMaxLength(30);
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(10)
                .HasComment("LEOPARDS EXPRESS")
                .HasColumnName("Division_code");
            entity.Property(e => e.FromWeight)
                .HasComment("1")
                .HasColumnName("from_weight");
            entity.Property(e => e.IsDelete)
                .HasColumnType("bit(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.IsUpdate)
                .HasColumnType("bit(1)")
                .HasColumnName("is_update");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.ModifiedBy)
                .HasColumnType("int(11)")
                .HasColumnName("Modified_By");
            entity.Property(e => e.OrgnCityId)
                .HasMaxLength(5)
                .HasColumnName("Orgn_City_ID");
            entity.Property(e => e.OtherCharges)
                .HasComment("Optional")
                .HasColumnName("Other_charges");
            entity.Property(e => e.PaymentType)
                .HasMaxLength(10)
                .HasColumnName("Payment_Type");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(10)
                .HasComment("Express/ OLE/INTL/GIFTWIFTS")
                .HasColumnName("product_code");
            entity.Property(e => e.RateType)
                .HasMaxLength(25)
                .HasComment("Discounted/Customized");
            entity.Property(e => e.RateTypeValue).HasComment("10% or 60");
            entity.Property(e => e.RatingZone)
                .HasMaxLength(50)
                .HasComment("W/S/D or any other can add")
                .HasColumnName("rating_zone");
            entity.Property(e => e.ReturnChargesType).HasMaxLength(100);
            entity.Property(e => e.ServiceCategoryCode)
                .HasMaxLength(10)
                .HasComment("overnight/MTD-5KG/YELLOWBOX-5")
                .HasColumnName("service_category_code");
            entity.Property(e => e.ServiceCode)
                .HasMaxLength(10)
                .HasComment("OverNight/DTN/")
                .HasColumnName("service_code");
            entity.Property(e => e.ShipmentCodeId)
                .HasColumnType("int(11)")
                .HasColumnName("Shipment_code_id");
            entity.Property(e => e.StandardAddTerrif).HasColumnName("Standard_add_terrif");
            entity.Property(e => e.StandardTerrif).HasColumnName("Standard_terrif");
            entity.Property(e => e.SystemDateTime)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("System_DateTime");
            entity.Property(e => e.Tag).HasMaxLength(10);
            entity.Property(e => e.TariffId)
                .HasColumnType("int(11)")
                .HasColumnName("tariff_id");
            entity.Property(e => e.TariffYear)
                .HasMaxLength(100)
                .HasColumnName("Tariff_Year");
            entity.Property(e => e.TarrifRate)
                .HasComment("50")
                .HasColumnName("tarrif_rate");
            entity.Property(e => e.TerrifType)
                .HasMaxLength(50)
                .HasColumnName("Terrif_Type");
            entity.Property(e => e.ToWeight)
                .HasComment("500")
                .HasColumnName("to_weight");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updated_by");
            entity.Property(e => e.WeightType)
                .HasMaxLength(10)
                .HasComment("Gram/KG/")
                .HasColumnName("weight_type");
            entity.Property(e => e.WithGst)
                .HasColumnType("bit(1)")
                .HasColumnName("With_Gst");
            entity.Property(e => e.ZoneCityId)
                .HasComment("CityID for Zone Name")
                .HasColumnType("int(11)")
                .HasColumnName("Zone_City_ID");
            entity.Property(e => e.ZoneName)
                .HasMaxLength(30)
                .HasColumnName("Zone_Name");
            entity.Property(e => e.ZoneTypeId).HasColumnType("int(10)");
            entity.Property(e => e.ZoneTypeName).HasMaxLength(100);
        });

        modelBuilder.Entity<LssRefRatingZone>(entity =>
        {
            entity.HasKey(e => e.RzoneId).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_rating_zones")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.RzoneId)
                .HasColumnType("int(11)")
                .HasColumnName("RZoneID");
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(10)
                .HasColumnName("division_code");
            entity.Property(e => e.IsDelete)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.RzoneCode)
                .HasMaxLength(200)
                .HasColumnName("RZoneCode");
            entity.Property(e => e.RzoneName)
                .HasMaxLength(200)
                .HasColumnName("RZoneName");
        });

        modelBuilder.Entity<LssRefService>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_services")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.CzProd)
                .HasMaxLength(10)
                .HasColumnName("CZ_PROD");
            entity.Property(e => e.CzServ)
                .HasMaxLength(10)
                .HasColumnName("CZ_SERV");
            entity.Property(e => e.CzTag)
                .HasMaxLength(10)
                .HasColumnName("CZ_TAG");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.IsDelete)
                .HasColumnType("bit(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.IsKycHide)
                .HasColumnType("int(1)")
                .HasColumnName("isKycHide");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(10)
                .HasComment("Express/ OLE/INTL/GIFTWIFTS")
                .HasColumnName("product_code");
            entity.Property(e => e.ServiceCode)
                .HasMaxLength(10)
                .HasComment("OverNight/DTN/")
                .HasColumnName("service_code");
            entity.Property(e => e.ServiceName)
                .HasMaxLength(50)
                .HasColumnName("service_name");
            entity.Property(e => e.SortOrder)
                .HasColumnType("int(11)")
                .HasColumnName("sort_order");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(10)
                .HasComment("use will parent calculation like (MOFA/HEC/INS/Health ins/vechiel Ins /NORMAL)")
                .HasColumnName("transaction_type");
            entity.Property(e => e.Tztype)
                .HasMaxLength(10)
                .HasColumnName("TZType");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updated_by");
        });

        modelBuilder.Entity<LssRefServicesCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_services_category")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.IsDelete)
                .HasColumnType("bit(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.IsKycHide)
                .HasColumnType("int(1)")
                .HasColumnName("isKycHide");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.RateCalculation)
                .HasMaxLength(10)
                .HasColumnName("rate_calculation");
            entity.Property(e => e.ServiceCategoryCode)
                .HasMaxLength(10)
                .HasColumnName("service_category_code");
            entity.Property(e => e.ServiceCategoryName)
                .HasMaxLength(50)
                .HasColumnName("service_category_name");
            entity.Property(e => e.ServiceCode)
                .HasMaxLength(10)
                .HasColumnName("service_code");
            entity.Property(e => e.SortOrder)
                .HasColumnType("int(11)")
                .HasColumnName("sort_order");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updated_by");
        });

        modelBuilder.Entity<LssRefStandardTerrifEcom>(entity =>
        {
            entity.HasKey(e => new { e.DivisionCode, e.ProductCode, e.ServiceCode, e.ServiceCategoryCode, e.Zone, e.FromWeight, e.ToWeight, e.AddWeight, e.ZoneTypeName })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0, 0, 0, 0, 0, 0, 0 });

            entity
                .ToTable("lss_ref_standard_terrif_ecom")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.StId, "st_id");

            entity.Property(e => e.DivisionCode)
                .HasMaxLength(10)
                .HasColumnName("Division_Code")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(10)
                .HasColumnName("Product_Code")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.ServiceCode)
                .HasMaxLength(10)
                .HasColumnName("Service_Code")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.ServiceCategoryCode)
                .HasMaxLength(10)
                .HasColumnName("Service_Category_Code")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Zone)
                .HasMaxLength(20)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.FromWeight).HasColumnName("From_weight");
            entity.Property(e => e.ToWeight).HasColumnName("To_Weight");
            entity.Property(e => e.AddWeight).HasColumnName("Add_Weight");
            entity.Property(e => e.ZoneTypeName)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.ActualAddTerrif).HasColumnName("Actual_add_terrif");
            entity.Property(e => e.ActualTerrif).HasColumnName("Actual_terrif");
            entity.Property(e => e.BaseLineAddTerrif).HasColumnName("Base_Line_add_terrif");
            entity.Property(e => e.BaseLineTerrif).HasColumnName("Base_Line_terrif");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.StId)
                .HasColumnType("int(11)")
                .HasColumnName("st_id");
            entity.Property(e => e.StandardAddTerrif).HasColumnName("Standard_add_terrif");
            entity.Property(e => e.StandardTerrif).HasColumnName("Standard_terrif");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnType("int(11)")
                .HasColumnName("status");
            entity.Property(e => e.TariffYear)
                .HasMaxLength(100)
                .HasColumnName("Tariff_Year")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<LssRefZoneMatrix>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("lss_ref_zone_matrix")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.Id, "Id");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Distance).HasColumnName("distance");
            entity.Property(e => e.DstnCityCode)
                .HasMaxLength(200)
                .HasColumnName("dstn_City_Code");
            entity.Property(e => e.DstnCityId)
                .HasColumnType("int(11)")
                .HasColumnName("dstn_city_id");
            entity.Property(e => e.IsDelete)
                .HasColumnType("bit(1)")
                .HasColumnName("is_delete");
            entity.Property(e => e.Lat)
                .HasMaxLength(300)
                .HasColumnName("lat");
            entity.Property(e => e.Long)
                .HasMaxLength(300)
                .HasColumnName("long");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.Olezone)
                .HasMaxLength(30)
                .HasColumnName("OLEZone");
            entity.Property(e => e.OrgnCityCode)
                .HasMaxLength(200)
                .HasColumnName("orgn_city_Code");
            entity.Property(e => e.OrgnCityId)
                .HasColumnType("int(11)")
                .HasColumnName("orgn_city_id");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(30)
                .HasColumnName("product_code");
            entity.Property(e => e.Provience).HasMaxLength(30);
            entity.Property(e => e.RatingZone)
                .HasMaxLength(30)
                .HasColumnName("rating_zone");
            entity.Property(e => e.RatingZoneProv)
                .HasMaxLength(30)
                .HasColumnName("rating_zone_prov");
            entity.Property(e => e.ServiceCode)
                .HasMaxLength(30)
                .HasColumnName("service_code");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updated_by");
            entity.Property(e => e.Zone).HasMaxLength(30);
            entity.Property(e => e.ZoneName).HasMaxLength(30);
        });

        modelBuilder.Entity<OmsLeopardsCity>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("PRIMARY");

            entity
                .ToTable("oms_leopards_city")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.CityId)
                .ValueGeneratedNever()
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id");
            entity.Property(e => e.Activity)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("activity");
            entity.Property(e => e.Barcode)
                .HasMaxLength(45)
                .HasColumnName("barcode");
            entity.Property(e => e.CityIdMbag)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id_mbag");
            entity.Property(e => e.CityIdMix)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id_mix");
            entity.Property(e => e.CityIdPbag)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("city_id_pbag");
            entity.Property(e => e.CityName)
                .HasMaxLength(45)
                .HasColumnName("city_name");
            entity.Property(e => e.CityShortName)
                .HasMaxLength(45)
                .HasColumnName("City_Short_Name");
            entity.Property(e => e.CityType)
                .HasMaxLength(15)
                .HasColumnName("city_type");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.MMixType)
                .HasMaxLength(45)
                .HasColumnName("m_mix_type");
            entity.Property(e => e.MTransitType)
                .HasMaxLength(45)
                .HasColumnName("m_transit_type");
            entity.Property(e => e.PTransitType)
                .HasMaxLength(45)
                .HasColumnName("p_transit_type");
            entity.Property(e => e.Province)
                .HasMaxLength(45)
                .HasColumnName("province");
            entity.Property(e => e.Zone)
                .HasMaxLength(45)
                .HasColumnName("zone");
        });

        modelBuilder.Entity<TriggerLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("trigger_log");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Createdon)
                .HasColumnType("datetime")
                .HasColumnName("createdon");
            entity.Property(e => e.Msg)
                .HasMaxLength(255)
                .HasColumnName("msg");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
