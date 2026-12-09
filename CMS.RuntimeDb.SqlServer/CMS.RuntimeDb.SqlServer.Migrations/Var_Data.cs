using System;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace CMS.RuntimeDb.SqlServer.Migrations;

[DbContext(typeof(RuntimeDbContext))]
[Migration("20231101095954_Var_Data")]
public class Var_Data : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("var_data", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("int").Annotation("SqlServer:Identity", "1, 1"),
			exit_value = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
			exit_client_value = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
			create_time = table.Column<DateTime>("datetime2"),
			update_time = table.Column<DateTime>("datetime2")
		}, null, table =>
		{
			table.PrimaryKey("pk_var_data", x => x.id);
		});
		migrationBuilder.UpdateData("roles", "id", new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"), "concurrency_stamp", "face0820-71f1-4bf3-aba5-bc57f20e298f");
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("var_data");
		migrationBuilder.UpdateData("roles", "id", new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"), "concurrency_stamp", "161d4d7e-0954-4228-bba0-2314ddc12ef0");
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "6.0.16").HasAnnotation("Relational:MaxIdentifierLength", 128);
		modelBuilder.UseIdentityColumns(1L);
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier")
				.HasColumnName("id");
			b.Property<string>("ConcurrencyStamp").HasColumnType("nvarchar(max)").HasColumnName("concurrency_stamp");
			b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(450)")
				.HasColumnName("name");
			b.Property<string>("NormalizedName").HasColumnType("nvarchar(max)").HasColumnName("normalized_name");
			b.Property<string>("Remark").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("remark");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_roles");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_roles_name");
			b.ToTable("roles", (string?)null);
			b.HasData(new
			{
				Id = new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
				ConcurrencyStamp = "face0820-71f1-4bf3-aba5-bc57f20e298f",
				Name = "Tourist",
				NormalizedName = "TOURIST",
				Remark = "",
				Sort = 1,
				UpdateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			});
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSRoleClaim", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<string>("ClaimType").IsRequired().HasColumnType("nvarchar(450)")
				.HasColumnName("claim_type");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("nvarchar(max)")
				.HasColumnName("claim_value");
			b.Property<Guid>("RoleId").HasColumnType("uniqueidentifier").HasColumnName("role_id");
			b.Property<byte>("Type").HasColumnType("tinyint").HasColumnName("type");
			b.HasKey("Id").HasName("pk_role_claims");
			b.HasIndex("RoleId", "ClaimType").IsUnique().HasDatabaseName("ix_role_claims_role_id_claim_type");
			b.ToTable("role_claims", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUser", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier")
				.HasColumnName("id");
			b.Property<int>("AccessFailedCount").HasColumnType("int").HasColumnName("access_failed_count");
			b.Property<string>("ConcurrencyStamp").HasColumnType("nvarchar(max)").HasColumnName("concurrency_stamp");
			b.Property<string>("Email").HasColumnType("nvarchar(max)").HasColumnName("email");
			b.Property<bool>("EmailConfirmed").HasColumnType("bit").HasColumnName("email_confirmed");
			b.Property<bool>("LockoutEnabled").HasColumnType("bit").HasColumnName("lockout_enabled");
			b.Property<DateTimeOffset?>("LockoutEnd").HasColumnType("datetimeoffset").HasColumnName("lockout_end");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("name");
			b.Property<string>("NormalizedEmail").HasColumnType("nvarchar(max)").HasColumnName("normalized_email");
			b.Property<string>("NormalizedUserName").HasColumnType("nvarchar(max)").HasColumnName("normalized_user_name");
			b.Property<Guid>("OrganizationId").HasColumnType("uniqueidentifier").HasColumnName("organization_id");
			b.Property<string>("PasswordHash").HasColumnType("nvarchar(max)").HasColumnName("password_hash");
			b.Property<string>("PhoneNumber").HasColumnType("nvarchar(max)").HasColumnName("phone_number");
			b.Property<bool>("PhoneNumberConfirmed").HasColumnType("bit").HasColumnName("phone_number_confirmed");
			b.Property<string>("SecurityStamp").HasColumnType("nvarchar(max)").HasColumnName("security_stamp");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort");
			b.Property<bool>("TwoFactorEnabled").HasColumnType("bit").HasColumnName("two_factor_enabled");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.Property<string>("UserName").IsRequired().HasColumnType("nvarchar(450)")
				.HasColumnName("user_name");
			b.HasKey("Id").HasName("pk_users");
			b.HasIndex("UserName").IsUnique().HasDatabaseName("ix_users_user_name");
			b.ToTable("users", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaim", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<string>("ClaimType").IsRequired().HasColumnType("nvarchar(450)")
				.HasColumnName("claim_type");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("nvarchar(max)")
				.HasColumnName("claim_value");
			b.Property<Guid>("UserId").HasColumnType("uniqueidentifier").HasColumnName("user_id");
			b.HasKey("Id").HasName("pk_user_claims");
			b.HasIndex("UserId", "ClaimType").IsUnique().HasDatabaseName("ix_user_claims_user_id_claim_type");
			b.ToTable("user_claims", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaimDefinition", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier")
				.HasColumnName("id");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("name");
			b.Property<string>("OptionsValue").IsRequired().HasColumnType("json")
				.HasColumnName("options_value");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort");
			b.Property<string>("Tips").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("tips");
			b.Property<byte>("Type").HasColumnType("tinyint").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_cms_user_claim_definition");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_cms_user_claim_definition_name");
			b.ToTable("cms_user_claim_definition", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserLogin", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier")
				.HasColumnName("user_id");
			b.Property<string>("LoginProvider").HasColumnType("nvarchar(max)").HasColumnName("login_provider");
			b.Property<string>("ProviderDisplayName").HasColumnType("nvarchar(max)").HasColumnName("provider_display_name");
			b.Property<string>("ProviderKey").HasColumnType("nvarchar(max)").HasColumnName("provider_key");
			b.HasKey("UserId").HasName("pk_user_logins");
			b.ToTable("user_logins", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").HasColumnType("uniqueidentifier").HasColumnName("user_id");
			b.Property<Guid>("RoleId").HasColumnType("uniqueidentifier").HasColumnName("role_id");
			b.HasKey("UserId", "RoleId").HasName("pk_user_roles");
			b.ToTable("user_roles", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserToken", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier")
				.HasColumnName("user_id");
			b.Property<string>("LoginProvider").HasColumnType("nvarchar(max)").HasColumnName("login_provider");
			b.Property<string>("Name").HasColumnType("nvarchar(max)").HasColumnName("name");
			b.Property<string>("Value").HasColumnType("nvarchar(max)").HasColumnName("value");
			b.HasKey("UserId").HasName("pk_user_tokens");
			b.ToTable("user_tokens", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.DeviceLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id");
			b.Property<long>("Id").UseIdentityColumn(1L);
			b.Property<string>("Device").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("device");
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json")
				.HasColumnName("dynamic_params");
			b.Property<string>("Group").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("group");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("operator");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time");
			b.Property<string>("TagDescription").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("tag_description");
			b.Property<string>("TagName").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("tag_name");
			b.Property<byte>("Type").HasColumnType("tinyint").HasColumnName("type");
			b.HasKey("Id").HasName("pk_device_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_device_log_record_time");
			b.ToTable("device_log", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.LoginLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id");
			b.Property<long>("Id").UseIdentityColumn(1L);
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("operator");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time");
			b.Property<byte>("Type").HasColumnType("tinyint").HasColumnName("type");
			b.HasKey("Id").HasName("pk_login_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_login_log_record_time");
			b.ToTable("login_log", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.ModuleLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id");
			b.Property<long>("Id").UseIdentityColumn(1L);
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json")
				.HasColumnName("dynamic_params");
			b.Property<string>("ModuleKey").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("module_key");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("operator");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time");
			b.Property<string>("Target").IsRequired().HasColumnType("nvarchar(max)")
				.HasColumnName("target");
			b.Property<byte>("Type").HasColumnType("tinyint").HasColumnName("type");
			b.HasKey("Id").HasName("pk_module_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_module_log_record_time");
			b.ToTable("module_log", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.Organization", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier")
				.HasColumnName("id");
			b.Property<string>("Description").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("description");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("name");
			b.Property<Guid>("ParentId").HasColumnType("uniqueidentifier").HasColumnName("parent_id");
			b.Property<Guid>("RoleId").HasColumnType("uniqueidentifier").HasColumnName("role_id");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_organization");
			b.HasIndex("Name", "ParentId").IsUnique().HasDatabaseName("ix_organization_name_parent_id");
			b.ToTable("organization", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.RuntimeValue.Models.Entities.VarData", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<DateTime>("CreateTime").HasColumnType("datetime2").HasColumnName("create_time");
			b.Property<string>("ExitClientValue").HasColumnType("nvarchar(max)").HasColumnName("exit_client_value");
			b.Property<string>("ExitValue").HasColumnType("nvarchar(max)").HasColumnName("exit_value");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_var_data");
			b.ToTable("var_data", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.Curve", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<string>("Color").IsRequired().HasMaxLength(10)
				.HasColumnType("nvarchar(10)")
				.HasColumnName("color");
			b.Property<DateTime>("CreateTime").HasColumnType("datetime2").HasColumnName("create_time");
			b.Property<int>("CurveGroupId").HasColumnType("int").HasColumnName("curve_group_id");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("nvarchar(50)")
				.HasColumnName("name");
			b.Property<int>("Partition").HasColumnType("int").HasColumnName("partition");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("nvarchar(50)")
				.HasColumnName("tag_name");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.Property<int>("YAxis").HasColumnType("int").HasColumnName("y_axis");
			b.HasKey("Id").HasName("pk_curve");
			b.ToTable("curve", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveBusinessLabel", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<DateTime>("CreateTime").HasColumnType("datetime2").HasColumnName("create_time");
			b.Property<int>("CurveGroupId").HasColumnType("int").HasColumnName("curve_group_id");
			b.Property<bool>("IsAttachAnnotation").HasColumnType("bit").HasColumnName("is_attach_annotation");
			b.Property<bool>("IsHistory").HasColumnType("bit").HasColumnName("is_history");
			b.Property<bool>("IsRealTime").HasColumnType("bit").HasColumnName("is_real_time");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("nvarchar(50)")
				.HasColumnName("name");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("nvarchar(50)")
				.HasColumnName("tag_name");
			b.Property<int>("Type").HasColumnType("int").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_curve_business_label");
			b.ToTable("curve_business_label", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveGroup", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<DateTime>("CreateTime").HasColumnType("datetime2").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("nvarchar(50)")
				.HasColumnName("name");
			b.Property<string>("RealTimeClearSignal").HasMaxLength(50).HasColumnType("nvarchar(50)")
				.HasColumnName("real_time_clear_signal");
			b.Property<int>("RealTimeClearSignalRule").HasMaxLength(10).HasColumnType("int")
				.HasColumnName("real_time_clear_signal_rule");
			b.Property<int>("RealTimeRenderFreq").HasMaxLength(50).HasColumnType("int")
				.HasColumnName("real_time_render_freq");
			b.Property<string>("RealTimeRenderFreqUnit").IsRequired().HasMaxLength(5)
				.HasColumnType("nvarchar(5)")
				.HasColumnName("real_time_render_freq_unit");
			b.Property<string>("RealTimeRenderSignal").HasMaxLength(50).HasColumnType("nvarchar(50)")
				.HasColumnName("real_time_render_signal");
			b.Property<int>("RealTimeRenderSignalRule").HasMaxLength(10).HasColumnType("int")
				.HasColumnName("real_time_render_signal_rule");
			b.Property<bool>("RealTimeSignalEnabled").HasColumnType("bit").HasColumnName("real_time_signal_enabled");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_curve_group");
			b.ToTable("curve_group", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveGroupTrigger", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<DateTime>("CreateTime").HasColumnType("datetime2").HasColumnName("create_time");
			b.Property<int>("CurveGroupId").HasColumnType("int").HasColumnName("curve_group_id");
			b.Property<DateTime?>("RealTimeRenderSignalLastTriggerTime").HasColumnType("datetime2").HasColumnName("real_time_render_signal_last_trigger_time");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_curve_group_trigger");
			b.ToTable("curve_group_trigger", (string?)null);
		});
	}
}
