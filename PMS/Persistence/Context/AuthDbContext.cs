using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PMS.Domain.Entities.lcs_user;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace PMS.Infrastructure.Persistence.Context;

public partial class AuthDbContext : DbContext
{
    public AuthDbContext()
    {
    }

    public AuthDbContext(DbContextOptions<AuthDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DashboardChart> DashboardCharts { get; set; }

    public virtual DbSet<DashboardRolemapping> DashboardRolemappings { get; set; }

    public virtual DbSet<HrRbiIncentiveDetail> HrRbiIncentiveDetails { get; set; }

    public virtual DbSet<Notificationsusersmapping> Notificationsusersmappings { get; set; }

    public virtual DbSet<Reportapiuser> Reportapiusers { get; set; }

    public virtual DbSet<Reportlog> Reportlogs { get; set; }

    public virtual DbSet<Tfausercode> Tfausercodes { get; set; }

    public virtual DbSet<UserApiuser> UserApiusers { get; set; }

    public virtual DbSet<UserApiusermapping> UserApiusermappings { get; set; }

    public virtual DbSet<UserApplication> UserApplications { get; set; }

    public virtual DbSet<UserApplicationmapping> UserApplicationmappings { get; set; }

    public virtual DbSet<UserApplicationmode> UserApplicationmodes { get; set; }

    public virtual DbSet<UserBoUser> UserBoUsers { get; set; }

    public virtual DbSet<UserLocationmapping> UserLocationmappings { get; set; }

    public virtual DbSet<UserLoginduration> UserLogindurations { get; set; }

    public virtual DbSet<UserModule> UserModules { get; set; }

    public virtual DbSet<UserOrganogram> UserOrganograms { get; set; }

    public virtual DbSet<UserReportmapping> UserReportmappings { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<UserRolelocationmapping> UserRolelocationmappings { get; set; }

    public virtual DbSet<UserRolemapping> UserRolemappings { get; set; }

    public virtual DbSet<UserRolesright> UserRolesrights { get; set; }

    public virtual DbSet<UserScreen> UserScreens { get; set; }

    public virtual DbSet<UserSubmodule> UserSubmodules { get; set; }

    public virtual DbSet<UserUser> UserUsers { get; set; }

    public virtual DbSet<UserUserright> UserUserrights { get; set; }

    public virtual DbSet<UserUsertype> UserUsertypes { get; set; }

    public virtual DbSet<Userloginlog> Userloginlogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=172.16.0.10;database=lcs_user;uid=erpapp;pwd=ywr8zxzDbNj^K)y#_Ht3;sslmode=none", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.27-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8_general_ci")
            .HasCharSet("utf8");

        modelBuilder.Entity<DashboardChart>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("dashboard_charts")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.ChartName).HasMaxLength(30);
        });

        modelBuilder.Entity<DashboardRolemapping>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("dashboard_rolemapping")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.ChartId, "fk_chartsmapping");

            entity.HasIndex(e => e.RoleId, "fk_rolechartsmapping");

            entity.Property(e => e.ChartId).HasColumnType("int(11)");
            entity.Property(e => e.RoleId).HasColumnType("int(11)");
        });

        modelBuilder.Entity<HrRbiIncentiveDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("hr_rbi_incentive_detail")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.Property(e => e.ClientId)
                .HasMaxLength(10)
                .HasColumnName("client_id");
            entity.Property(e => e.CnNumber)
                .HasMaxLength(11)
                .HasColumnName("CN_Number");
            entity.Property(e => e.CourId)
                .HasMaxLength(5)
                .HasColumnName("Cour_Id");
            entity.Property(e => e.CourName)
                .HasMaxLength(50)
                .HasColumnName("Cour_Name");
            entity.Property(e => e.CreateBy)
                .HasColumnType("int(11)")
                .HasColumnName("Create_By");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.FinalIncentive).HasPrecision(12, 2);
            entity.Property(e => e.Month)
                .HasColumnType("int(11)")
                .HasColumnName("month");
            entity.Property(e => e.NewIncentive).HasPrecision(12, 2);
            entity.Property(e => e.OldIncentive).HasPrecision(12, 2);
            entity.Property(e => e.RateId)
                .HasColumnType("int(11)")
                .HasColumnName("RateID");
            entity.Property(e => e.ShimpmentType).HasMaxLength(20);
            entity.Property(e => e.ShipmentTypeId)
                .HasColumnType("int(11)")
                .HasColumnName("ShipmentTypeID");
            entity.Property(e => e.StationId)
                .HasMaxLength(5)
                .HasColumnName("Station_id");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(12, 2)
                .HasColumnName("Total_Amount");
            entity.Property(e => e.TotalWeight)
                .HasPrecision(12, 2)
                .HasColumnName("Total_Weight");
            entity.Property(e => e.WeightSlab).HasMaxLength(20);
            entity.Property(e => e.Year)
                .HasColumnType("int(11)")
                .HasColumnName("year");
        });

        modelBuilder.Entity<Notificationsusersmapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("notificationsusersmapping");

            entity.HasIndex(e => e.TypeId, "fk_notiTpe_idx");

            entity.HasIndex(e => e.UserId, "fk_userId_idx");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("ID");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.TypeId)
                .HasColumnType("int(11)")
                .HasColumnName("TypeID");
            entity.Property(e => e.UserId)
                .HasColumnType("int(11)")
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<Reportapiuser>(entity =>
        {
            entity.HasKey(e => e.UserName).HasName("PRIMARY");

            entity.ToTable("reportapiusers");

            entity.HasIndex(e => e.UserId, "UserID");

            entity.Property(e => e.UserName).HasMaxLength(100);
            entity.Property(e => e.ActiveToken).HasMaxLength(1000);
            entity.Property(e => e.CityId)
                .HasMaxLength(5)
                .HasColumnName("CityID");
            entity.Property(e => e.Company).HasMaxLength(200);
            entity.Property(e => e.Department).HasMaxLength(200);
            entity.Property(e => e.HashKey).HasMaxLength(500);
            entity.Property(e => e.Password).HasMaxLength(200);
            entity.Property(e => e.UserId)
                .ValueGeneratedOnAdd()
                .HasColumnName("UserID");
            entity.Property(e => e.Zone).HasMaxLength(3);
        });

        modelBuilder.Entity<Reportlog>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("reportlog");

            entity.Property(e => e.DownloadTime)
                .HasColumnType("datetime")
                .HasColumnName("Download_Time");
            entity.Property(e => e.ReportName)
                .HasMaxLength(100)
                .HasColumnName("Report_Name");
            entity.Property(e => e.UserId)
                .HasMaxLength(20)
                .HasDefaultValueSql("'0'")
                .HasColumnName("User_id");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .HasColumnName("User_name");
        });

        modelBuilder.Entity<Tfausercode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tfausercodes");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Code).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.EmpNo).HasMaxLength(14);
            entity.Property(e => e.IsAuthenticate)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)");
            entity.Property(e => e.PhoneNumber).HasMaxLength(11);
            entity.Property(e => e.UserId).HasColumnType("int(11)");
        });

        modelBuilder.Entity<UserApiuser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user_apiusers");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.ApiKey).HasMaxLength(50);
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserApiusermapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user_apiusermapping");

            entity.HasIndex(e => e.ApiId, "fkapiid");

            entity.HasIndex(e => e.ApiUserId, "fkapiuserid");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.ApiId).HasColumnType("int(11)");
            entity.Property(e => e.ApiUserId).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserApplication>(entity =>
        {
            entity.HasKey(e => e.ApplicationId).HasName("PRIMARY");

            entity.ToTable("user_application");

            entity.Property(e => e.ApplicationId).HasColumnType("int(11)");
            entity.Property(e => e.ApplicationModeId).HasColumnType("int(11)");
            entity.Property(e => e.CompanyId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.IsSmsAllow).HasColumnType("bit(1)");
            entity.Property(e => e.Name).HasMaxLength(25);
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserApplicationmapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user_applicationmapping");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.ApplicationId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.IsLogin).HasColumnType("bit(1)");
            entity.Property(e => e.UserId).HasColumnType("int(11)");
        });

        modelBuilder.Entity<UserApplicationmode>(entity =>
        {
            entity.HasKey(e => e.ApplicationModeId).HasName("PRIMARY");

            entity.ToTable("user_applicationmode");

            entity.Property(e => e.ApplicationModeId).HasColumnType("int(11)");
            entity.Property(e => e.CompanyId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.Name).HasMaxLength(25);
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserBoUser>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("user_bo_users");

            entity.HasIndex(e => new { e.Userid, e.CentralBoId }, "composit");

            entity.HasIndex(e => e.Id, "id");

            entity.Property(e => e.BoNature)
                .HasMaxLength(50)
                .HasColumnName("BO_Nature");
            entity.Property(e => e.CentralBoId)
                .HasComment("780")
                .HasColumnName("central_bo_id");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("b'1'")
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.Userid).HasColumnName("userid");
        });

        modelBuilder.Entity<UserLocationmapping>(entity =>
        {
            entity.HasKey(e => e.UserLocationMappingId).HasName("PRIMARY");

            entity.ToTable("user_locationmapping");

            entity.HasIndex(e => e.UserId, "indx_1");

            entity.HasIndex(e => e.LocationId, "indx_2");

            entity.Property(e => e.UserLocationMappingId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.LocationId).HasColumnType("int(11)");
            entity.Property(e => e.Lut)
                .HasDefaultValueSql("'0'")
                .HasColumnName("lut");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnType("int(11)");
        });

        modelBuilder.Entity<UserLoginduration>(entity =>
        {
            entity.HasKey(e => e.LoginDurationId).HasName("PRIMARY");

            entity.ToTable("user_loginduration");

            entity.Property(e => e.LoginDurationId).HasColumnType("int(11)");
            entity.Property(e => e.CompanyId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Duration).HasColumnType("int(11)");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserModule>(entity =>
        {
            entity.HasKey(e => e.ModuleId).HasName("PRIMARY");

            entity.ToTable("user_module");

            entity.Property(e => e.ModuleId).HasColumnType("int(11)");
            entity.Property(e => e.CompanyId).HasColumnType("int(11)");
            entity.Property(e => e.CountryId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(50);
            entity.Property(e => e.DisplayCode).HasColumnType("int(11)");
            entity.Property(e => e.IconPath).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.IsInventory)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.Name).HasMaxLength(45);
            entity.Property(e => e.OldId).HasColumnType("int(11)");
            entity.Property(e => e.OtherName).HasMaxLength(30);
            entity.Property(e => e.ShortName).HasMaxLength(20);
            entity.Property(e => e.SortOrder).HasColumnType("int(5)");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserOrganogram>(entity =>
        {
            entity.HasKey(e => e.OrganogramId).HasName("PRIMARY");

            entity.ToTable("user_organogram");

            entity.Property(e => e.OrganogramId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.DepartmentId).HasColumnType("int(11)");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.ParentId).HasColumnType("int(11)");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnType("int(11)");
        });

        modelBuilder.Entity<UserReportmapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user_reportmapping");

            entity.HasIndex(e => e.UserId, "indx_1");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.Lut)
                .HasDefaultValueSql("'0'")
                .HasColumnName("lut");
            entity.Property(e => e.ReportId).HasColumnType("int(11)");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnType("int(11)");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PRIMARY");

            entity.ToTable("user_role");

            entity.Property(e => e.RoleId).HasColumnType("int(11)");
            entity.Property(e => e.CompanyId).HasColumnType("int(11)");
            entity.Property(e => e.CountryId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.IsNavigator)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)");
            entity.Property(e => e.Name).HasMaxLength(45);
            entity.Property(e => e.OldId).HasColumnType("int(11)");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserRolelocationmapping>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("user_rolelocationmapping");

            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.LocationId).HasColumnType("int(11)");
            entity.Property(e => e.RoleId).HasColumnType("int(11)");
            entity.Property(e => e.RoleLocationMappingId).HasColumnType("int(11)");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserRolemapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user_rolemapping");

            entity.HasIndex(e => e.UserId, "indx_1");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.RoleId).HasColumnType("int(11)");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnType("int(11)");
        });

        modelBuilder.Entity<UserRolesright>(entity =>
        {
            entity.HasKey(e => e.RoleRightId).HasName("PRIMARY");

            entity.ToTable("user_rolesright", tb => tb.HasComment("			"));

            entity.Property(e => e.RoleRightId).HasColumnType("int(11)");
            entity.Property(e => e.CompanyId).HasColumnType("int(11)");
            entity.Property(e => e.CountryId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.IsAdd).HasColumnType("bit(1)");
            entity.Property(e => e.IsDelete).HasColumnType("bit(1)");
            entity.Property(e => e.IsEdit).HasColumnType("bit(1)");
            entity.Property(e => e.IsReverse).HasColumnType("bit(1)");
            entity.Property(e => e.IsView).HasColumnType("bit(1)");
            entity.Property(e => e.Lut)
                .HasDefaultValueSql("'0'")
                .HasColumnName("lut");
            entity.Property(e => e.OldId).HasColumnType("int(11)");
            entity.Property(e => e.RoleId).HasColumnType("int(11)");
            entity.Property(e => e.ScreenId).HasColumnType("int(11)");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserScreen>(entity =>
        {
            entity.HasKey(e => e.ScreenId).HasName("PRIMARY");

            entity.ToTable("user_screen");

            entity.Property(e => e.ScreenId).HasColumnType("int(11)");
            entity.Property(e => e.Action).HasMaxLength(100);
            entity.Property(e => e.Area).HasMaxLength(45);
            entity.Property(e => e.CompanyId).HasColumnType("int(11)");
            entity.Property(e => e.Controller).HasMaxLength(100);
            entity.Property(e => e.CountryId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.DisplayCode).HasColumnType("int(11)");
            entity.Property(e => e.FullUrl).HasMaxLength(2000);
            entity.Property(e => e.IconPath).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.ModuleId).HasColumnType("int(11)");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.OldId).HasColumnType("int(11)");
            entity.Property(e => e.Parameters).HasMaxLength(45);
            entity.Property(e => e.ShortName).HasMaxLength(20);
            entity.Property(e => e.SortOrder).HasColumnType("int(5)");
            entity.Property(e => e.SubModuleId).HasColumnType("int(11)");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserSubmodule>(entity =>
        {
            entity.HasKey(e => e.SubModuleId).HasName("PRIMARY");

            entity.ToTable("user_submodule");

            entity.Property(e => e.SubModuleId).HasColumnType("int(11)");
            entity.Property(e => e.CompanyId).HasColumnType("int(11)");
            entity.Property(e => e.CountryId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.IconPath).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.Lut).HasColumnName("lut");
            entity.Property(e => e.ModuleId).HasColumnType("int(11)");
            entity.Property(e => e.Name).HasMaxLength(45);
            entity.Property(e => e.OldId).HasColumnType("int(11)");
            entity.Property(e => e.ShortName).HasMaxLength(20);
            entity.Property(e => e.SortOrder).HasColumnType("int(5)");
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("user_users");

            entity.HasIndex(e => e.ApplicationId, "fk_appId_idx");

            entity.HasIndex(e => e.CompanyId, "fk_company_idx");

            entity.HasIndex(e => e.ExpiryDate, "fk_durationId_idx");

            entity.HasIndex(e => e.Email, "fk_email");

            entity.HasIndex(e => e.Password, "fk_password");

            entity.HasIndex(e => e.RoleId, "fk_roleId_idx");

            entity.HasIndex(e => e.UserTypeId, "fk_usertype_idx");

            entity.Property(e => e.UserId).HasColumnType("int(11)");
            entity.Property(e => e.ApplicationId).HasColumnType("int(11)");
            entity.Property(e => e.ApplicationIdsString).HasColumnType("text");
            entity.Property(e => e.BlockWidget).HasColumnType("bit(1)");
            entity.Property(e => e.CityId).HasColumnType("int(11)");
            entity.Property(e => e.CityIdsString).HasMaxLength(45);
            entity.Property(e => e.CnuserTypeId)
                .HasColumnType("int(11)")
                .HasColumnName("CNUserTypeId");
            entity.Property(e => e.CompanyId).HasColumnType("int(11)");
            entity.Property(e => e.CountryId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.DefaultLocationId).HasColumnType("int(11)");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.ExpiryDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.IsAdvertisment)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)");
            entity.Property(e => e.IsLocked).HasColumnType("bit(1)");
            entity.Property(e => e.IsLogin).HasColumnType("bit(1)");
            entity.Property(e => e.IsManager)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)");
            entity.Property(e => e.IsZonalAccountant)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)");
            entity.Property(e => e.LocationIdsString).HasColumnType("text");
            entity.Property(e => e.LogPeriod).HasColumnType("int(11)");
            entity.Property(e => e.LoginDate).HasColumnType("datetime");
            entity.Property(e => e.Lut)
                .HasDefaultValueSql("'0'")
                .HasColumnName("lut");
            entity.Property(e => e.MacAddress).HasMaxLength(20);
            entity.Property(e => e.ModuleIdsString).HasColumnType("text");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.ParentId).HasColumnType("int(11)");
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.PhoneNo).HasMaxLength(11);
            entity.Property(e => e.ProfilePicture).HasMaxLength(200);
            entity.Property(e => e.RelationalId).HasColumnType("int(11)");
            entity.Property(e => e.ReportsIdsString).HasColumnType("text");
            entity.Property(e => e.RoleId).HasColumnType("int(11)");
            entity.Property(e => e.SubModuleIdsString).HasColumnType("text");
            entity.Property(e => e.Tfa)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)")
                .HasColumnName("TFA");
            entity.Property(e => e.Tfacode)
                .HasColumnType("int(11)")
                .HasColumnName("TFACode");
            entity.Property(e => e.Token).HasMaxLength(50);
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
            entity.Property(e => e.UserTypeId).HasColumnType("int(11)");
            entity.Property(e => e.WidgetLogin).HasColumnType("bit(1)");
            entity.Property(e => e.ZoneId).HasColumnType("int(11)");
        });

        modelBuilder.Entity<UserUserright>(entity =>
        {
            entity.HasKey(e => e.UserRightId).HasName("PRIMARY");

            entity.ToTable("user_userright");

            entity.HasIndex(e => e.UserId, "indx_1");

            entity.HasIndex(e => e.ScreenId, "indx_2");

            entity.Property(e => e.UserRightId).HasColumnType("int(11)");
            entity.Property(e => e.Add).HasColumnType("bit(1)");
            entity.Property(e => e.CompanyId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Delete).HasColumnType("bit(1)");
            entity.Property(e => e.Edit).HasColumnType("bit(1)");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.Lut)
                .HasDefaultValueSql("'0'")
                .HasColumnName("lut");
            entity.Property(e => e.Reverse).HasColumnType("bit(1)");
            entity.Property(e => e.ScreenId).HasColumnType("int(11)");
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnType("int(11)");
            entity.Property(e => e.View).HasColumnType("bit(1)");
        });

        modelBuilder.Entity<UserUsertype>(entity =>
        {
            entity.HasKey(e => e.UserTypeId).HasName("PRIMARY");

            entity.ToTable("user_usertype");

            entity.Property(e => e.UserTypeId).HasColumnType("int(11)");
            entity.Property(e => e.CompanyId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnType("bit(1)");
            entity.Property(e => e.Name).HasMaxLength(45);
            entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
            entity.Property(e => e.UpdationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Userloginlog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("userloginlogs");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.CreationDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.TfacodeId)
                .HasColumnType("int(11)")
                .HasColumnName("TFACodeId");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
