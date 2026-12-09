using System;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace CMS.RuntimeDb.SqlServer.Migrations;

[DbContext(typeof(RuntimeDbContext))]
[Migration("20230703115832_InitialCreate")]
public class InitialCreate : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("cms_user_claim_definition", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("uniqueidentifier");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("nvarchar(255)", null, maxLength);
			OperationBuilder<AddColumnOperation> type = table.Column<byte>("tinyint");
			OperationBuilder<AddColumnOperation> options_value = table.Column<string>("nvarchar(2048)");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				type = type,
				options_value = options_value,
				tips = table.Column<string>("nvarchar(255)", null, maxLength),
				sort = table.Column<int>("int"),
				update_time = table.Column<DateTime>("datetime2")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_cms_user_claim_definition", x => x.id);
		});
		migrationBuilder.CreateTable("curve", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int").Annotation("SqlServer:Identity", "1, 1");
			OperationBuilder<AddColumnOperation> curve_group_id = table.Column<int>("int");
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("nvarchar(50)", null, maxLength);
			maxLength = 10;
			OperationBuilder<AddColumnOperation> color = table.Column<string>("nvarchar(10)", null, maxLength);
			maxLength = 50;
			return new
			{
				id = id,
				curve_group_id = curve_group_id,
				name = name,
				color = color,
				tag_name = table.Column<string>("nvarchar(50)", null, maxLength),
				partition = table.Column<int>("int"),
				y_axis = table.Column<int>("int"),
				sort_order = table.Column<int>("int"),
				create_time = table.Column<DateTime>("datetime2"),
				update_time = table.Column<DateTime>("datetime2")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve", x => x.id);
		});
		migrationBuilder.CreateTable("curve_business_label", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int").Annotation("SqlServer:Identity", "1, 1");
			OperationBuilder<AddColumnOperation> curve_group_id = table.Column<int>("int");
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("nvarchar(50)", null, maxLength);
			maxLength = 50;
			return new
			{
				id = id,
				curve_group_id = curve_group_id,
				name = name,
				tag_name = table.Column<string>("nvarchar(50)", null, maxLength),
				type = table.Column<int>("int"),
				is_real_time = table.Column<bool>("bit"),
				is_history = table.Column<bool>("bit"),
				is_attach_annotation = table.Column<bool>("bit"),
				sort_order = table.Column<int>("int"),
				create_time = table.Column<DateTime>("datetime2"),
				update_time = table.Column<DateTime>("datetime2")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_business_label", x => x.id);
		});
		migrationBuilder.CreateTable("curve_group", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int").Annotation("SqlServer:Identity", "1, 1");
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("nvarchar(50)", null, maxLength);
			OperationBuilder<AddColumnOperation> sort_order = table.Column<int>("int");
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_render_freq = table.Column<int>("int", null, maxLength);
			maxLength = 5;
			OperationBuilder<AddColumnOperation> real_time_render_freq_unit = table.Column<string>("nvarchar(5)", null, maxLength);
			OperationBuilder<AddColumnOperation> real_time_signal_enabled = table.Column<bool>("bit");
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_render_signal = table.Column<string>("nvarchar(50)", null, maxLength, rowVersion: false, null, nullable: true);
			maxLength = 10;
			OperationBuilder<AddColumnOperation> real_time_render_signal_rule = table.Column<int>("int", null, maxLength);
			OperationBuilder<AddColumnOperation> real_time_render_signal_last_trigger_time = table.Column<DateTime>("datetime2", null, null, rowVersion: false, null, nullable: true);
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_clear_signal = table.Column<string>("nvarchar(50)", null, maxLength, rowVersion: false, null, nullable: true);
			maxLength = 10;
			return new
			{
				id = id,
				name = name,
				sort_order = sort_order,
				real_time_render_freq = real_time_render_freq,
				real_time_render_freq_unit = real_time_render_freq_unit,
				real_time_signal_enabled = real_time_signal_enabled,
				real_time_render_signal = real_time_render_signal,
				real_time_render_signal_rule = real_time_render_signal_rule,
				real_time_render_signal_last_trigger_time = real_time_render_signal_last_trigger_time,
				real_time_clear_signal = real_time_clear_signal,
				real_time_clear_signal_rule = table.Column<int>("int", null, maxLength),
				create_time = table.Column<DateTime>("datetime2"),
				update_time = table.Column<DateTime>("datetime2")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_group", x => x.id);
		});
		migrationBuilder.CreateTable("device_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint").Annotation("SqlServer:Identity", "1, 1");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> device = table.Column<string>("nvarchar(255)", null, maxLength);
			maxLength = 255;
			OperationBuilder<AddColumnOperation> operationBuilder = table.Column<string>("nvarchar(255)", null, maxLength);
			maxLength = 255;
			OperationBuilder<AddColumnOperation> tag_name = table.Column<string>("nvarchar(255)", null, maxLength);
			maxLength = 255;
			OperationBuilder<AddColumnOperation> tag_description = table.Column<string>("nvarchar(255)", null, maxLength);
			OperationBuilder<AddColumnOperation> dynamic_params = table.Column<string>("nvarchar(2048)");
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("datetime2");
			maxLength = 255;
			return new
			{
				id = id,
				device = device,
				group = operationBuilder,
				tag_name = tag_name,
				tag_description = tag_description,
				dynamic_params = dynamic_params,
				record_time = record_time,
				@operator = table.Column<string>("nvarchar(255)", null, maxLength, rowVersion: false, "operator"),
				type = table.Column<byte>("tinyint")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_device_log", x => x.id);
		});
		migrationBuilder.CreateTable("login_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint").Annotation("SqlServer:Identity", "1, 1");
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("datetime2");
			int? maxLength = 255;
			return new
			{
				id = id,
				record_time = record_time,
				@operator = table.Column<string>("nvarchar(255)", null, maxLength, rowVersion: false, "operator"),
				type = table.Column<byte>("tinyint")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_login_log", x => x.id);
		});
		migrationBuilder.CreateTable("module_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint").Annotation("SqlServer:Identity", "1, 1");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> module_key = table.Column<string>("nvarchar(255)", null, maxLength);
			OperationBuilder<AddColumnOperation> target = table.Column<string>("nvarchar(max)");
			OperationBuilder<AddColumnOperation> dynamic_params = table.Column<string>("nvarchar(2048)");
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("datetime2");
			maxLength = 255;
			return new
			{
				id = id,
				module_key = module_key,
				target = target,
				dynamic_params = dynamic_params,
				record_time = record_time,
				@operator = table.Column<string>("nvarchar(255)", null, maxLength, rowVersion: false, "operator"),
				type = table.Column<byte>("tinyint")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_module_log", x => x.id);
		});
		migrationBuilder.CreateTable("organization", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("uniqueidentifier");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("nvarchar(255)", null, maxLength);
			OperationBuilder<AddColumnOperation> parent_id = table.Column<Guid>("uniqueidentifier");
			OperationBuilder<AddColumnOperation> role_id = table.Column<Guid>("uniqueidentifier");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				parent_id = parent_id,
				role_id = role_id,
				description = table.Column<string>("nvarchar(255)", null, maxLength),
				sort = table.Column<int>("int"),
				update_time = table.Column<DateTime>("datetime2")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_organization", x => x.id);
		});
		migrationBuilder.CreateTable("role_claims", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("int").Annotation("SqlServer:Identity", "1, 1"),
			claim_type = table.Column<string>("nvarchar(450)"),
			claim_value = table.Column<string>("nvarchar(max)"),
			type = table.Column<byte>("tinyint"),
			role_id = table.Column<Guid>("uniqueidentifier")
		}, null, table =>
		{
			table.PrimaryKey("pk_role_claims", x => x.id);
		});
		migrationBuilder.CreateTable("roles", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("uniqueidentifier");
			OperationBuilder<AddColumnOperation> name = table.Column<string>("nvarchar(450)");
			int? maxLength = 255;
			return new
			{
				id = id,
				name = name,
				remark = table.Column<string>("nvarchar(255)", null, maxLength),
				sort = table.Column<int>("int"),
				update_time = table.Column<DateTime>("datetime2"),
				normalized_name = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
				concurrency_stamp = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true)
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_roles", x => x.id);
		});
		migrationBuilder.CreateTable("user_claims", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("int").Annotation("SqlServer:Identity", "1, 1"),
			claim_type = table.Column<string>("nvarchar(450)"),
			claim_value = table.Column<string>("nvarchar(max)"),
			user_id = table.Column<Guid>("uniqueidentifier")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_claims", x => x.id);
		});
		migrationBuilder.CreateTable("user_logins", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("uniqueidentifier"),
			login_provider = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
			provider_key = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
			provider_display_name = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true)
		}, null, table =>
		{
			table.PrimaryKey("pk_user_logins", x => x.user_id);
		});
		migrationBuilder.CreateTable("user_roles", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("uniqueidentifier"),
			role_id = table.Column<Guid>("uniqueidentifier")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
		});
		migrationBuilder.CreateTable("user_tokens", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("uniqueidentifier"),
			login_provider = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
			name = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
			value = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true)
		}, null, table =>
		{
			table.PrimaryKey("pk_user_tokens", x => x.user_id);
		});
		migrationBuilder.CreateTable("users", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("uniqueidentifier");
			OperationBuilder<AddColumnOperation> user_name = table.Column<string>("nvarchar(450)");
			int? maxLength = 255;
			return new
			{
				id = id,
				user_name = user_name,
				name = table.Column<string>("nvarchar(255)", null, maxLength),
				organization_id = table.Column<Guid>("uniqueidentifier"),
				sort = table.Column<int>("int"),
				update_time = table.Column<DateTime>("datetime2"),
				normalized_user_name = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
				email = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
				normalized_email = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
				email_confirmed = table.Column<bool>("bit"),
				password_hash = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
				security_stamp = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
				concurrency_stamp = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
				phone_number = table.Column<string>("nvarchar(max)", null, null, rowVersion: false, null, nullable: true),
				phone_number_confirmed = table.Column<bool>("bit"),
				two_factor_enabled = table.Column<bool>("bit"),
				lockout_end = table.Column<DateTimeOffset>("datetimeoffset", null, null, rowVersion: false, null, nullable: true),
				lockout_enabled = table.Column<bool>("bit"),
				access_failed_count = table.Column<int>("int")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_users", x => x.id);
		});
		migrationBuilder.InsertData("roles", new string[7] { "id", "concurrency_stamp", "name", "normalized_name", "remark", "sort", "update_time" }, new object[7]
		{
			new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
			"cd4efcf3-25db-44cb-855d-2b56395ab5dc",
			"Tourist",
			"TOURIST",
			"",
			1,
			new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
		});
		migrationBuilder.CreateIndex("ix_cms_user_claim_definition_name", "cms_user_claim_definition", "name", null, unique: true);
		migrationBuilder.CreateIndex("ix_device_log_record_time", "device_log", "record_time");
		migrationBuilder.CreateIndex("ix_login_log_record_time", "login_log", "record_time");
		migrationBuilder.CreateIndex("ix_module_log_record_time", "module_log", "record_time");
		migrationBuilder.CreateIndex("ix_organization_name_parent_id", "organization", new string[2] { "name", "parent_id" }, null, unique: true);
		migrationBuilder.CreateIndex("ix_role_claims_role_id_claim_type", "role_claims", new string[2] { "role_id", "claim_type" }, null, unique: true);
		migrationBuilder.CreateIndex("ix_roles_name", "roles", "name", null, unique: true);
		migrationBuilder.CreateIndex("ix_user_claims_user_id_claim_type", "user_claims", new string[2] { "user_id", "claim_type" }, null, unique: true);
		migrationBuilder.CreateIndex("ix_users_user_name", "users", "user_name", null, unique: true);
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("cms_user_claim_definition");
		migrationBuilder.DropTable("curve");
		migrationBuilder.DropTable("curve_business_label");
		migrationBuilder.DropTable("curve_group");
		migrationBuilder.DropTable("device_log");
		migrationBuilder.DropTable("login_log");
		migrationBuilder.DropTable("module_log");
		migrationBuilder.DropTable("organization");
		migrationBuilder.DropTable("role_claims");
		migrationBuilder.DropTable("roles");
		migrationBuilder.DropTable("user_claims");
		migrationBuilder.DropTable("user_logins");
		migrationBuilder.DropTable("user_roles");
		migrationBuilder.DropTable("user_tokens");
		migrationBuilder.DropTable("users");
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
				ConcurrencyStamp = "cd4efcf3-25db-44cb-855d-2b56395ab5dc",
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
			b.Property<DateTime?>("RealTimeRenderSignalLastTriggerTime").HasColumnType("datetime2").HasColumnName("real_time_render_signal_last_trigger_time");
			b.Property<int>("RealTimeRenderSignalRule").HasMaxLength(10).HasColumnType("int")
				.HasColumnName("real_time_render_signal_rule");
			b.Property<bool>("RealTimeSignalEnabled").HasColumnType("bit").HasColumnName("real_time_signal_enabled");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_curve_group");
			b.ToTable("curve_group", (string?)null);
		});
	}
}
