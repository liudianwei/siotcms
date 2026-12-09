using System;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace CMS.RuntimeDb.Migrations;

[DbContext(typeof(RuntimeDbContext))]
[Migration("20230601084506_Trend_Init")]
public class Trend_Init : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("curve", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			OperationBuilder<AddColumnOperation> curve_group_id = table.Column<int>("int");
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(50)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 10;
			OperationBuilder<AddColumnOperation> color = table.Column<string>("varchar(10)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 50;
			return new
			{
				id = id,
				curve_group_id = curve_group_id,
				name = name,
				color = color,
				tag_name = table.Column<string>("varchar(50)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4"),
				partition = table.Column<ushort>("smallint unsigned"),
				y_axis = table.Column<ushort>("smallint unsigned"),
				sort_order = table.Column<int>("int"),
				create_time = table.Column<DateTime>("datetime(6)"),
				update_time = table.Column<DateTime>("datetime(6)")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("curve_business_label", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			OperationBuilder<AddColumnOperation> curve_group_id = table.Column<int>("int");
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(50)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 50;
			return new
			{
				id = id,
				curve_group_id = curve_group_id,
				name = name,
				tag_name = table.Column<string>("varchar(50)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4"),
				type = table.Column<int>("int"),
				is_real_time = table.Column<bool>("tinyint(1)"),
				is_history = table.Column<bool>("tinyint(1)"),
				is_attach_annotation = table.Column<bool>("tinyint(1)"),
				sort_order = table.Column<int>("int"),
				create_time = table.Column<DateTime>("datetime(6)"),
				update_time = table.Column<DateTime>("datetime(6)")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_business_label", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("curve_group", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(50)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> sort_order = table.Column<int>("int");
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_render_freq = table.Column<int>("int", null, maxLength);
			maxLength = 5;
			OperationBuilder<AddColumnOperation> real_time_render_freq_unit = table.Column<string>("varchar(5)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> real_time_render_signal_enabled = table.Column<bool>("tinyint(1)");
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_render_signal = table.Column<string>("varchar(50)", null, maxLength, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 10;
			OperationBuilder<AddColumnOperation> real_time_render_signal_rule = table.Column<int>("int", null, maxLength);
			OperationBuilder<AddColumnOperation> real_time_render_signal_last_trigger_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: true);
			OperationBuilder<AddColumnOperation> real_time_clear_signal_enabled = table.Column<bool>("tinyint(1)");
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_clear_signal = table.Column<string>("varchar(50)", null, maxLength, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 10;
			return new
			{
				id = id,
				name = name,
				sort_order = sort_order,
				real_time_render_freq = real_time_render_freq,
				real_time_render_freq_unit = real_time_render_freq_unit,
				real_time_render_signal_enabled = real_time_render_signal_enabled,
				real_time_render_signal = real_time_render_signal,
				real_time_render_signal_rule = real_time_render_signal_rule,
				real_time_render_signal_last_trigger_time = real_time_render_signal_last_trigger_time,
				real_time_clear_signal_enabled = real_time_clear_signal_enabled,
				real_time_clear_signal = real_time_clear_signal,
				real_time_clear_signal_rule = table.Column<int>("int", null, maxLength),
				create_time = table.Column<DateTime>("datetime(6)"),
				update_time = table.Column<DateTime>("datetime(6)")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_group", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.UpdateData("roles", "id", new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"), "concurrency_stamp", "6e6363e5-aadc-45a3-b867-81f7b6edd486");
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("curve");
		migrationBuilder.DropTable("curve_business_label");
		migrationBuilder.DropTable("curve_group");
		migrationBuilder.UpdateData("roles", "id", new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"), "concurrency_stamp", "d97be976-bd67-4275-a493-4913ec59ce45");
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "6.0.11").HasAnnotation("Relational:MaxIdentifierLength", 64);
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("id");
			b.Property<string>("ConcurrencyStamp").HasColumnType("longtext").HasColumnName("concurrency_stamp");
			b.Property<string>("Name").IsRequired().HasColumnType("varchar(255)")
				.HasColumnName("name");
			b.Property<string>("NormalizedName").HasColumnType("longtext").HasColumnName("normalized_name");
			b.Property<string>("Remark").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("remark");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_roles");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_roles_name");
			b.ToTable("roles", (string?)null);
			b.HasData(new
			{
				Id = new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
				ConcurrencyStamp = "6e6363e5-aadc-45a3-b867-81f7b6edd486",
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
			b.Property<string>("ClaimType").IsRequired().HasColumnType("varchar(255)")
				.HasColumnName("claim_type");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("longtext")
				.HasColumnName("claim_value");
			b.Property<Guid>("RoleId").HasColumnType("char(36)").HasColumnName("role_id");
			b.Property<byte>("Type").HasColumnType("tinyint unsigned").HasColumnName("type");
			b.HasKey("Id").HasName("pk_role_claims");
			b.HasIndex("RoleId", "ClaimType").IsUnique().HasDatabaseName("ix_role_claims_role_id_claim_type");
			b.ToTable("role_claims", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUser", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("id");
			b.Property<int>("AccessFailedCount").HasColumnType("int").HasColumnName("access_failed_count");
			b.Property<string>("ConcurrencyStamp").HasColumnType("longtext").HasColumnName("concurrency_stamp");
			b.Property<string>("Email").HasColumnType("longtext").HasColumnName("email");
			b.Property<bool>("EmailConfirmed").HasColumnType("tinyint(1)").HasColumnName("email_confirmed");
			b.Property<bool>("LockoutEnabled").HasColumnType("tinyint(1)").HasColumnName("lockout_enabled");
			b.Property<DateTimeOffset?>("LockoutEnd").HasColumnType("datetime(6)").HasColumnName("lockout_end");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("name");
			b.Property<string>("NormalizedEmail").HasColumnType("longtext").HasColumnName("normalized_email");
			b.Property<string>("NormalizedUserName").HasColumnType("longtext").HasColumnName("normalized_user_name");
			b.Property<Guid>("OrganizationId").HasColumnType("char(36)").HasColumnName("organization_id");
			b.Property<string>("PasswordHash").HasColumnType("longtext").HasColumnName("password_hash");
			b.Property<string>("PhoneNumber").HasColumnType("longtext").HasColumnName("phone_number");
			b.Property<bool>("PhoneNumberConfirmed").HasColumnType("tinyint(1)").HasColumnName("phone_number_confirmed");
			b.Property<string>("SecurityStamp").HasColumnType("longtext").HasColumnName("security_stamp");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort");
			b.Property<bool>("TwoFactorEnabled").HasColumnType("tinyint(1)").HasColumnName("two_factor_enabled");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time");
			b.Property<string>("UserName").IsRequired().HasColumnType("varchar(255)")
				.HasColumnName("user_name");
			b.HasKey("Id").HasName("pk_users");
			b.HasIndex("UserName").IsUnique().HasDatabaseName("ix_users_user_name");
			b.ToTable("users", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaim", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<string>("ClaimType").IsRequired().HasColumnType("varchar(255)")
				.HasColumnName("claim_type");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("longtext")
				.HasColumnName("claim_value");
			b.Property<Guid>("UserId").HasColumnType("char(36)").HasColumnName("user_id");
			b.HasKey("Id").HasName("pk_user_claims");
			b.HasIndex("UserId", "ClaimType").IsUnique().HasDatabaseName("ix_user_claims_user_id_claim_type");
			b.ToTable("user_claims", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaimDefinition", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("id");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("name");
			b.Property<string>("OptionsValue").IsRequired().HasColumnType("json")
				.HasColumnName("options_value");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort");
			b.Property<string>("Tips").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("tips");
			b.Property<byte>("Type").HasColumnType("tinyint unsigned").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_cms_user_claim_definition");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_cms_user_claim_definition_name");
			b.ToTable("cms_user_claim_definition", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserLogin", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("user_id");
			b.Property<string>("LoginProvider").HasColumnType("longtext").HasColumnName("login_provider");
			b.Property<string>("ProviderDisplayName").HasColumnType("longtext").HasColumnName("provider_display_name");
			b.Property<string>("ProviderKey").HasColumnType("longtext").HasColumnName("provider_key");
			b.HasKey("UserId").HasName("pk_user_logins");
			b.ToTable("user_logins", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").HasColumnType("char(36)").HasColumnName("user_id");
			b.Property<Guid>("RoleId").HasColumnType("char(36)").HasColumnName("role_id");
			b.HasKey("UserId", "RoleId").HasName("pk_user_roles");
			b.ToTable("user_roles", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserToken", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("user_id");
			b.Property<string>("LoginProvider").HasColumnType("longtext").HasColumnName("login_provider");
			b.Property<string>("Name").HasColumnType("longtext").HasColumnName("name");
			b.Property<string>("Value").HasColumnType("longtext").HasColumnName("value");
			b.HasKey("UserId").HasName("pk_user_tokens");
			b.ToTable("user_tokens", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.DeviceLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id");
			b.Property<string>("Device").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("device");
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json")
				.HasColumnName("dynamic_params");
			b.Property<string>("Group").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("group");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("operator");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time");
			b.Property<string>("TagDescription").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("tag_description");
			b.Property<string>("TagName").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("tag_name");
			b.Property<byte>("Type").HasColumnType("tinyint unsigned").HasColumnName("type");
			b.HasKey("Id").HasName("pk_device_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_device_log_record_time");
			b.ToTable("device_log", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.LoginLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("operator");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time");
			b.Property<byte>("Type").HasColumnType("tinyint unsigned").HasColumnName("type");
			b.HasKey("Id").HasName("pk_login_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_login_log_record_time");
			b.ToTable("login_log", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.ModuleLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id");
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json")
				.HasColumnName("dynamic_params");
			b.Property<string>("ModuleKey").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("module_key");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("operator");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time");
			b.Property<string>("Target").IsRequired().HasColumnType("longtext")
				.HasColumnName("target");
			b.Property<byte>("Type").HasColumnType("tinyint unsigned").HasColumnName("type");
			b.HasKey("Id").HasName("pk_module_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_module_log_record_time");
			b.ToTable("module_log", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.Organization", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("id");
			b.Property<string>("Description").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("description");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("name");
			b.Property<Guid>("ParentId").HasColumnType("char(36)").HasColumnName("parent_id");
			b.Property<Guid>("RoleId").HasColumnType("char(36)").HasColumnName("role_id");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_organization");
			b.HasIndex("Name", "ParentId").IsUnique().HasDatabaseName("ix_organization_name_parent_id");
			b.ToTable("organization", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.Curve", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<string>("Color").IsRequired().HasMaxLength(10)
				.HasColumnType("varchar(10)")
				.HasColumnName("color");
			b.Property<DateTime>("CreateTime").HasColumnType("datetime(6)").HasColumnName("create_time");
			b.Property<int>("CurveGroupId").HasColumnType("int").HasColumnName("curve_group_id");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("varchar(50)")
				.HasColumnName("name");
			b.Property<ushort>("Partition").HasColumnType("smallint unsigned").HasColumnName("partition");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("varchar(50)")
				.HasColumnName("tag_name");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time");
			b.Property<ushort>("YAxis").HasColumnType("smallint unsigned").HasColumnName("y_axis");
			b.HasKey("Id").HasName("pk_curve");
			b.ToTable("curve", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveBusinessLabel", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("datetime(6)").HasColumnName("create_time");
			b.Property<int>("CurveGroupId").HasColumnType("int").HasColumnName("curve_group_id");
			b.Property<bool>("IsAttachAnnotation").HasColumnType("tinyint(1)").HasColumnName("is_attach_annotation");
			b.Property<bool>("IsHistory").HasColumnType("tinyint(1)").HasColumnName("is_history");
			b.Property<bool>("IsRealTime").HasColumnType("tinyint(1)").HasColumnName("is_real_time");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("varchar(50)")
				.HasColumnName("name");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("varchar(50)")
				.HasColumnName("tag_name");
			b.Property<int>("Type").HasColumnType("int").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_curve_business_label");
			b.ToTable("curve_business_label", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveGroup", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("datetime(6)").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("varchar(50)")
				.HasColumnName("name");
			b.Property<string>("RealTimeClearSignal").HasMaxLength(50).HasColumnType("varchar(50)")
				.HasColumnName("real_time_clear_signal");
			b.Property<bool>("RealTimeClearSignalEnabled").HasColumnType("tinyint(1)").HasColumnName("real_time_clear_signal_enabled");
			b.Property<int>("RealTimeClearSignalRule").HasMaxLength(10).HasColumnType("int")
				.HasColumnName("real_time_clear_signal_rule");
			b.Property<int>("RealTimeRenderFreq").HasMaxLength(50).HasColumnType("int")
				.HasColumnName("real_time_render_freq");
			b.Property<string>("RealTimeRenderFreqUnit").IsRequired().HasMaxLength(5)
				.HasColumnType("varchar(5)")
				.HasColumnName("real_time_render_freq_unit");
			b.Property<string>("RealTimeRenderSignal").HasMaxLength(50).HasColumnType("varchar(50)")
				.HasColumnName("real_time_render_signal");
			b.Property<bool>("RealTimeRenderSignalEnabled").HasColumnType("tinyint(1)").HasColumnName("real_time_render_signal_enabled");
			b.Property<DateTime?>("RealTimeRenderSignalLastTriggerTime").HasColumnType("datetime(6)").HasColumnName("real_time_render_signal_last_trigger_time");
			b.Property<int>("RealTimeRenderSignalRule").HasMaxLength(10).HasColumnType("int")
				.HasColumnName("real_time_render_signal_rule");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_curve_group");
			b.ToTable("curve_group", (string?)null);
		});
	}
}
