using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PMS.Domain.Entities.lcs_pms;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace PMS.Infrastructure.Persistence.Context;

public partial class PmsDbContext : DbContext
{
    public PmsDbContext()
    {
    }

    public PmsDbContext(DbContextOptions<PmsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<PmsAppNotification> PmsAppNotifications { get; set; }

    public virtual DbSet<PmsLogCalendar> PmsLogCalendars { get; set; }

    public virtual DbSet<PmsLogPickup> PmsLogPickups { get; set; }

    public virtual DbSet<PmsLogPickupHist> PmsLogPickupHists { get; set; }

    public virtual DbSet<PmsRefPickuptype> PmsRefPickuptypes { get; set; }

    public virtual DbSet<PmsRefReason> PmsRefReasons { get; set; }

    public virtual DbSet<PmsRefSla> PmsRefSlas { get; set; }

    public virtual DbSet<PmsRefSource> PmsRefSources { get; set; }

    public virtual DbSet<PmsRefStatus> PmsRefStatuses { get; set; }

    public virtual DbSet<PmsRefVehicletype> PmsRefVehicletypes { get; set; }

    public virtual DbSet<PmsSla> PmsSlas { get; set; }

    public virtual DbSet<PmsTransCalendar> PmsTransCalendars { get; set; }

    public virtual DbSet<PmsTransClient> PmsTransClients { get; set; }

    public virtual DbSet<PmsTransPickup> PmsTransPickups { get; set; }

    public virtual DbSet<PmsTransPickup2425April2025> PmsTransPickup2425April2025s { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=172.16.0.10;database=lcs_pms;uid=Wajid_Dev;pwd=\"-EI{]/fQ-157{D;b&a10O6lB\";sslmode=none", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.27-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<PmsAppNotification>(entity =>
        {
            entity.HasKey(e => e.NotId).HasName("PRIMARY");

            entity
                .ToTable("pms_app_notification")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.NotId)
                .HasColumnType("int(11)")
                .HasColumnName("NotID");
            entity.Property(e => e.AppId)
                .HasColumnType("int(11)")
                .HasColumnName("AppID");
            entity.Property(e => e.ClientId).HasMaxLength(8);
            entity.Property(e => e.ClientName).HasMaxLength(150);
            entity.Property(e => e.EmpNo)
                .HasMaxLength(14)
                .HasColumnName("Emp_No");
            entity.Property(e => e.Message).HasMaxLength(150);
            entity.Property(e => e.PickupId).HasColumnType("int(11)");
            entity.Property(e => e.ScreenId).HasColumnType("int(11)");
            entity.Property(e => e.Title).HasMaxLength(150);
        });

        modelBuilder.Entity<PmsLogCalendar>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pms_log_calendar")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.ClientPId, "fk_clientid");

            entity.Property(e => e.ClientPId)
                .HasColumnType("int(11)")
                .HasColumnName("client_p_id");
            entity.Property(e => e.Day)
                .HasMaxLength(50)
                .HasColumnName("day");
            entity.Property(e => e.EndTime)
                .HasColumnType("time")
                .HasColumnName("end_time");
            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.LeopardId)
                .HasMaxLength(5)
                .HasColumnName("LeopardID");
            entity.Property(e => e.LeopardName).HasMaxLength(150);
            entity.Property(e => e.ShipmentTypeId).HasColumnType("int(11)");
            entity.Property(e => e.StartTime)
                .HasColumnType("time")
                .HasColumnName("start_time");
            entity.Property(e => e.VehicleTypeId).HasColumnType("int(11)");
        });

        modelBuilder.Entity<PmsLogPickup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pms_log_pickup")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.CalendarId, "fk_calendar");

            entity.HasIndex(e => e.SourceId, "fk_source");

            entity.HasIndex(e => e.CurrentStatus, "fk_status_id");

            entity.HasIndex(e => e.PickupTypeId, "fk_type");

            entity.HasIndex(e => e.VehicleTypeId, "fk_vehicle");

            entity.Property(e => e.ALatitude)
                .HasMaxLength(200)
                .HasColumnName("a_Latitude");
            entity.Property(e => e.ALongitude)
                .HasMaxLength(200)
                .HasColumnName("a_Longitude");
            entity.Property(e => e.AcceptTime).HasColumnType("time");
            entity.Property(e => e.Address).HasColumnType("text");
            entity.Property(e => e.CalendarId)
                .HasColumnType("int(11)")
                .HasColumnName("calendar_id");
            entity.Property(e => e.ClientId).HasMaxLength(10);
            entity.Property(e => e.ClientName).HasMaxLength(200);
            entity.Property(e => e.CourierId)
                .HasMaxLength(5)
                .HasColumnName("courier_id");
            entity.Property(e => e.CourierName).HasMaxLength(150);
            entity.Property(e => e.CpCell)
                .HasMaxLength(15)
                .HasColumnName("CP_Cell");
            entity.Property(e => e.CpEmail)
                .HasMaxLength(100)
                .HasColumnName("CP_Email");
            entity.Property(e => e.CpName)
                .HasMaxLength(150)
                .HasColumnName("CP_Name");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_on");
            entity.Property(e => e.CurrentRemarks)
                .HasColumnType("text")
                .HasColumnName("current_remarks");
            entity.Property(e => e.CurrentStatus)
                .HasColumnType("int(11)")
                .HasColumnName("current_status");
            entity.Property(e => e.DstnCityId)
                .HasColumnType("int(11)")
                .HasColumnName("dstn_city_id");
            entity.Property(e => e.EndTime)
                .HasColumnType("time")
                .HasColumnName("end_time");
            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("b'1'")
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.IsCompleted)
                .HasColumnType("bit(1)")
                .HasColumnName("is_completed");
            entity.Property(e => e.IsSmsSent)
                .HasColumnType("bit(1)")
                .HasColumnName("is_SMS_sent");
            entity.Property(e => e.LandMark).HasMaxLength(50);
            entity.Property(e => e.LocationId)
                .HasColumnType("int(11)")
                .HasColumnName("LocationID");
            entity.Property(e => e.PLatitude)
                .HasMaxLength(200)
                .HasColumnName("p_Latitude");
            entity.Property(e => e.PLongitude)
                .HasMaxLength(200)
                .HasColumnName("p_Longitude");
            entity.Property(e => e.PickCityId)
                .HasColumnType("int(11)")
                .HasColumnName("pick_city_id");
            entity.Property(e => e.PickedTime).HasColumnType("time");
            entity.Property(e => e.PickupTypeId)
                .HasColumnType("int(11)")
                .HasColumnName("pickup_type_id");
            entity.Property(e => e.Pieces)
                .HasColumnType("int(11)")
                .HasColumnName("pieces");
            entity.Property(e => e.ReasonId)
                .HasColumnType("int(11)")
                .HasColumnName("reasonId");
            entity.Property(e => e.ReqCityId)
                .HasColumnType("int(11)")
                .HasColumnName("req_city_id");
            entity.Property(e => e.RouteCode)
                .HasMaxLength(5)
                .HasColumnName("route_code");
            entity.Property(e => e.ShipmentCategoryId)
                .HasColumnType("int(11)")
                .HasColumnName("shipment_category_id");
            entity.Property(e => e.SourceId)
                .HasColumnType("int(11)")
                .HasColumnName("source_id");
            entity.Property(e => e.StartTime)
                .HasColumnType("time")
                .HasColumnName("start_time");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn)
                .HasColumnType("datetime")
                .HasColumnName("updated_on");
            entity.Property(e => e.VehicleTypeId)
                .HasColumnType("int(11)")
                .HasColumnName("vehicle_type_id");
            entity.Property(e => e.Weight)
                .HasPrecision(10)
                .HasColumnName("weight");
        });

        modelBuilder.Entity<PmsLogPickupHist>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pms_log_pickup_hist")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.CalendarId, "fk_calendar");

            entity.HasIndex(e => e.SourceId, "fk_source");

            entity.HasIndex(e => e.CurrentStatus, "fk_status_id");

            entity.HasIndex(e => e.PickupTypeId, "fk_type");

            entity.HasIndex(e => e.VehicleTypeId, "fk_vehicle");

            entity.Property(e => e.ALatitude)
                .HasMaxLength(200)
                .HasColumnName("a_Latitude");
            entity.Property(e => e.ALongitude)
                .HasMaxLength(200)
                .HasColumnName("a_Longitude");
            entity.Property(e => e.AcceptTime).HasColumnType("time");
            entity.Property(e => e.Address).HasColumnType("text");
            entity.Property(e => e.CalendarId).HasColumnName("calendar_id");
            entity.Property(e => e.ClientId).HasMaxLength(10);
            entity.Property(e => e.ClientName).HasMaxLength(200);
            entity.Property(e => e.CourierId)
                .HasMaxLength(5)
                .HasColumnName("courier_id");
            entity.Property(e => e.CourierName).HasMaxLength(150);
            entity.Property(e => e.CpCell)
                .HasMaxLength(15)
                .HasColumnName("CP_Cell");
            entity.Property(e => e.CpEmail)
                .HasMaxLength(100)
                .HasColumnName("CP_Email");
            entity.Property(e => e.CpName)
                .HasMaxLength(150)
                .HasColumnName("CP_Name");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_on");
            entity.Property(e => e.CurrentRemarks)
                .HasColumnType("text")
                .HasColumnName("current_remarks");
            entity.Property(e => e.CurrentStatus).HasColumnName("current_status");
            entity.Property(e => e.DstnCityId).HasColumnName("dstn_city_id");
            entity.Property(e => e.EndTime)
                .HasColumnType("time")
                .HasColumnName("end_time");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("b'1'")
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.IsCompleted)
                .HasColumnType("bit(1)")
                .HasColumnName("is_completed");
            entity.Property(e => e.IsSmsSent)
                .HasColumnType("bit(1)")
                .HasColumnName("is_SMS_sent");
            entity.Property(e => e.LandMark).HasMaxLength(50);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.PLatitude)
                .HasMaxLength(200)
                .HasColumnName("p_Latitude");
            entity.Property(e => e.PLongitude)
                .HasMaxLength(200)
                .HasColumnName("p_Longitude");
            entity.Property(e => e.PickCityId).HasColumnName("pick_city_id");
            entity.Property(e => e.PickedTime).HasColumnType("time");
            entity.Property(e => e.PickupTypeId).HasColumnName("pickup_type_id");
            entity.Property(e => e.Pieces).HasColumnName("pieces");
            entity.Property(e => e.ReasonId).HasColumnName("reasonId");
            entity.Property(e => e.ReqCityId).HasColumnName("req_city_id");
            entity.Property(e => e.RouteCode)
                .HasMaxLength(5)
                .HasColumnName("route_code");
            entity.Property(e => e.ShipmentCategoryId).HasColumnName("shipment_category_id");
            entity.Property(e => e.SourceId).HasColumnName("source_id");
            entity.Property(e => e.StartTime)
                .HasColumnType("time")
                .HasColumnName("start_time");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn)
                .HasColumnType("datetime")
                .HasColumnName("updated_on");
            entity.Property(e => e.VehicleTypeId).HasColumnName("vehicle_type_id");
            entity.Property(e => e.Weight)
                .HasPrecision(10)
                .HasColumnName("weight");
        });

        modelBuilder.Entity<PmsRefPickuptype>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("pms_ref_pickuptype")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.IsActive)
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PmsRefReason>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("pms_ref_reasons")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.StatusId, "fk_status");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Desc)
                .HasMaxLength(500)
                .HasColumnName("desc");
            entity.Property(e => e.IsActive)
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.StatusId)
                .HasColumnType("int(11)")
                .HasColumnName("status_id");
        });

        modelBuilder.Entity<PmsRefSla>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("pms_ref_sla")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("ID");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.SortId)
                .HasColumnType("int(11)")
                .HasColumnName("SortID");
            entity.Property(e => e.TimeDiff)
                .HasDefaultValueSql("'1'")
                .HasColumnType("int(11)");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updatedBy");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<PmsRefSource>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("pms_ref_sources")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.IsActive)
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.Link)
                .HasColumnType("text")
                .HasColumnName("link");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PmsRefStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("pms_ref_status")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Colour)
                .HasMaxLength(10)
                .HasColumnName("colour");
            entity.Property(e => e.IsActive)
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.SortingOrder).HasColumnType("int(11)");
        });

        modelBuilder.Entity<PmsRefVehicletype>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("pms_ref_vehicletype")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.IsAvailable)
                .HasDefaultValueSql("b'1'")
                .HasColumnType("bit(1)")
                .HasColumnName("is_available");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PmsSla>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("pms_sla")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.BillingType)
                .HasMaxLength(5)
                .HasColumnName("billing_type");
            entity.Property(e => e.IsActive)
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PmsTransCalendar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("pms_trans_calendar")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.ClientPId, "fk_clientid");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.ClientPId)
                .HasColumnType("int(11)")
                .HasColumnName("client_p_id");
            entity.Property(e => e.Day)
                .HasMaxLength(50)
                .HasColumnName("day");
            entity.Property(e => e.EndTime)
                .HasColumnType("time")
                .HasColumnName("end_time");
            entity.Property(e => e.LeopardId)
                .HasMaxLength(5)
                .HasColumnName("LeopardID");
            entity.Property(e => e.LeopardName).HasMaxLength(150);
            entity.Property(e => e.ShipmentTypeId).HasColumnType("int(11)");
            entity.Property(e => e.StartTime)
                .HasColumnType("time")
                .HasColumnName("start_time");
            entity.Property(e => e.VehicleTypeId).HasColumnType("int(11)");
        });

        modelBuilder.Entity<PmsTransClient>(entity =>
        {
            entity.HasKey(e => new { e.ClientPId, e.ClntId, e.CityId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0 });

            entity
                .ToTable("pms_trans_client")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => new { e.CityId, e.RecoveryCity, e.Lut }, "Index_3");

            entity.HasIndex(e => e.ClientPId, "id");

            entity.Property(e => e.ClientPId)
                .ValueGeneratedOnAdd()
                .HasColumnName("Client_p_id");
            entity.Property(e => e.ClntId)
                .HasMaxLength(7)
                .HasColumnName("CLNT_ID");
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("City_id");
            entity.Property(e => e.AcntOpenDate).HasColumnName("ACNT_OPEN_DATE");
            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.Address2)
                .HasMaxLength(200)
                .HasColumnName("ADDRESS2");
            entity.Property(e => e.BillingType)
                .HasMaxLength(5)
                .HasDefaultValueSql("'A'");
            entity.Property(e => e.Cell1).HasMaxLength(15);
            entity.Property(e => e.ClntBranch)
                .HasMaxLength(50)
                .HasColumnName("clnt_branch");
            entity.Property(e => e.ClntName)
                .HasMaxLength(50)
                .HasColumnName("CLNT_NAME");
            entity.Property(e => e.ClntStatusCode)
                .HasMaxLength(10)
                .HasColumnName("CLNT_STATUS_CODE");
            entity.Property(e => e.ContPerson1)
                .HasMaxLength(30)
                .HasColumnName("CONT_PERSON1");
            entity.Property(e => e.CourId)
                .HasMaxLength(5)
                .HasColumnName("Cour_id");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.IsScheduleActive)
                .HasDefaultValueSql("b'1'")
                .HasColumnType("bit(1)");
            entity.Property(e => e.LandMark).HasMaxLength(200);
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.PdShipment).HasColumnName("pd_shipment");
            entity.Property(e => e.PdWeight)
                .HasPrecision(10)
                .HasColumnName("pd_weight");
            entity.Property(e => e.RecoveryCity)
                .HasMaxLength(5)
                .HasColumnName("recovery_city");
            entity.Property(e => e.RouteCode).HasMaxLength(1000);
            entity.Property(e => e.SaleId)
                .HasMaxLength(5)
                .HasColumnName("Sale_id");
            entity.Property(e => e.UpdatedBy).HasColumnName("Updated_By");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<PmsTransPickup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("pms_trans_pickup")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.PickupDate, "PickupDate");

            entity.HasIndex(e => e.CalendarId, "fk_calendar");

            entity.HasIndex(e => e.PickCityId, "fk_pCity");

            entity.HasIndex(e => e.SourceId, "fk_source");

            entity.HasIndex(e => e.CurrentStatus, "fk_status_id");

            entity.HasIndex(e => e.PickupTypeId, "fk_type");

            entity.HasIndex(e => e.VehicleTypeId, "fk_vehicle");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.ALatitude)
                .HasMaxLength(200)
                .HasColumnName("a_Latitude");
            entity.Property(e => e.ALongitude)
                .HasMaxLength(200)
                .HasColumnName("a_Longitude");
            entity.Property(e => e.AcceptTime).HasColumnType("time");
            entity.Property(e => e.Address).HasColumnType("text");
            entity.Property(e => e.CalendarId)
                .HasColumnType("int(11)")
                .HasColumnName("calendar_id");
            entity.Property(e => e.ClientId).HasMaxLength(10);
            entity.Property(e => e.ClientName).HasMaxLength(200);
            entity.Property(e => e.CourierId)
                .HasMaxLength(5)
                .HasColumnName("courier_id");
            entity.Property(e => e.CourierName).HasMaxLength(150);
            entity.Property(e => e.CpCell)
                .HasMaxLength(15)
                .HasColumnName("CP_Cell");
            entity.Property(e => e.CpEmail)
                .HasMaxLength(100)
                .HasColumnName("CP_Email");
            entity.Property(e => e.CpName)
                .HasMaxLength(150)
                .HasColumnName("CP_Name");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_on");
            entity.Property(e => e.CurrentRemarks)
                .HasColumnType("text")
                .HasColumnName("current_remarks");
            entity.Property(e => e.CurrentStatus)
                .HasColumnType("int(11)")
                .HasColumnName("current_status");
            entity.Property(e => e.DstnCityId)
                .HasColumnType("int(11)")
                .HasColumnName("dstn_city_id");
            entity.Property(e => e.EndTime)
                .HasColumnType("time")
                .HasColumnName("end_time");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("b'1'")
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.IsCompleted)
                .HasColumnType("bit(1)")
                .HasColumnName("is_completed");
            entity.Property(e => e.IsSmsSent)
                .HasColumnType("bit(1)")
                .HasColumnName("is_SMS_sent");
            entity.Property(e => e.LandMark).HasMaxLength(50);
            entity.Property(e => e.LocationId)
                .HasColumnType("int(11)")
                .HasColumnName("LocationID");
            entity.Property(e => e.PLatitude)
                .HasMaxLength(200)
                .HasColumnName("p_Latitude");
            entity.Property(e => e.PLongitude)
                .HasMaxLength(200)
                .HasColumnName("p_Longitude");
            entity.Property(e => e.PickCityId)
                .HasColumnType("int(11)")
                .HasColumnName("pick_city_id");
            entity.Property(e => e.PickedTime).HasColumnType("time");
            entity.Property(e => e.PickupTypeId)
                .HasColumnType("int(11)")
                .HasColumnName("pickup_type_id");
            entity.Property(e => e.Pieces)
                .HasColumnType("int(11)")
                .HasColumnName("pieces");
            entity.Property(e => e.ReasonId)
                .HasColumnType("int(11)")
                .HasColumnName("reasonId");
            entity.Property(e => e.ReqCityId)
                .HasColumnType("int(11)")
                .HasColumnName("req_city_id");
            entity.Property(e => e.RouteCode)
                .HasMaxLength(5)
                .HasColumnName("route_code");
            entity.Property(e => e.ShipmentCategoryId)
                .HasColumnType("int(11)")
                .HasColumnName("shipment_category_id");
            entity.Property(e => e.SourceId)
                .HasColumnType("int(11)")
                .HasColumnName("source_id");
            entity.Property(e => e.StartTime)
                .HasColumnType("time")
                .HasColumnName("start_time");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("int(11)")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn)
                .HasColumnType("datetime")
                .HasColumnName("updated_on");
            entity.Property(e => e.VehicleTypeId)
                .HasColumnType("int(11)")
                .HasColumnName("vehicle_type_id");
            entity.Property(e => e.Weight)
                .HasPrecision(10)
                .HasColumnName("weight");
        });

        modelBuilder.Entity<PmsTransPickup2425April2025>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pms_trans_pickup_24_25_april_2025");

            entity.Property(e => e.ALatitude)
                .HasMaxLength(200)
                .HasColumnName("a_Latitude")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.ALongitude)
                .HasMaxLength(200)
                .HasColumnName("a_Longitude")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.AcceptTime).HasColumnType("time");
            entity.Property(e => e.Address)
                .HasColumnType("text")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.CalendarId).HasColumnName("calendar_id");
            entity.Property(e => e.ClientId)
                .HasMaxLength(10)
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.ClientName)
                .HasMaxLength(200)
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.CourierId)
                .HasMaxLength(5)
                .HasColumnName("courier_id")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.CourierName)
                .HasMaxLength(150)
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.CpCell)
                .HasMaxLength(15)
                .HasColumnName("CP_Cell")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.CpEmail)
                .HasMaxLength(100)
                .HasColumnName("CP_Email")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.CpName)
                .HasMaxLength(150)
                .HasColumnName("CP_Name")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_on");
            entity.Property(e => e.CurrentRemarks)
                .HasColumnType("text")
                .HasColumnName("current_remarks")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.CurrentStatus).HasColumnName("current_status");
            entity.Property(e => e.DstnCityId).HasColumnName("dstn_city_id");
            entity.Property(e => e.EndTime)
                .HasColumnType("time")
                .HasColumnName("end_time");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("b'1'")
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.IsCompleted)
                .HasColumnType("bit(1)")
                .HasColumnName("is_completed");
            entity.Property(e => e.IsSmsSent)
                .HasColumnType("bit(1)")
                .HasColumnName("is_SMS_sent");
            entity.Property(e => e.LandMark)
                .HasMaxLength(50)
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.PLatitude)
                .HasMaxLength(200)
                .HasColumnName("p_Latitude")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.PLongitude)
                .HasMaxLength(200)
                .HasColumnName("p_Longitude")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.PickCityId).HasColumnName("pick_city_id");
            entity.Property(e => e.PickedTime).HasColumnType("time");
            entity.Property(e => e.PickupTypeId).HasColumnName("pickup_type_id");
            entity.Property(e => e.Pieces).HasColumnName("pieces");
            entity.Property(e => e.ReasonId).HasColumnName("reasonId");
            entity.Property(e => e.ReqCityId).HasColumnName("req_city_id");
            entity.Property(e => e.RouteCode)
                .HasMaxLength(5)
                .HasColumnName("route_code")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.ShipmentCategoryId).HasColumnName("shipment_category_id");
            entity.Property(e => e.SourceId).HasColumnName("source_id");
            entity.Property(e => e.StartTime)
                .HasColumnType("time")
                .HasColumnName("start_time");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn)
                .HasColumnType("datetime")
                .HasColumnName("updated_on");
            entity.Property(e => e.VehicleTypeId).HasColumnName("vehicle_type_id");
            entity.Property(e => e.Weight)
                .HasPrecision(10)
                .HasColumnName("weight");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
