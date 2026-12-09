using System;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace CMS.RuntimeDb.Oracle.Migrations;

[DbContext(typeof(RuntimeDbContext))]
[Migration("20221116080239_InitialCreate")]
public class InitialCreate : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("cms_user_claim_definition", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("RAW(16)");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("NVARCHAR2(255)", null, maxLength);
			OperationBuilder<AddColumnOperation> type = table.Column<byte>("NUMBER(3)");
			OperationBuilder<AddColumnOperation> options_value = table.Column<string>("json(2000)");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				type = type,
				options_value = options_value,
				tips = table.Column<string>("NVARCHAR2(255)", null, maxLength),
				sort = table.Column<int>("NUMBER(10)"),
				update_time = table.Column<DateTime>("TIMESTAMP(7)")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_cms_user_claim_definition", x => x.id);
		});
		migrationBuilder.CreateTable("device_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("NUMBER(19)").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> device = table.Column<string>("NVARCHAR2(255)", null, maxLength);
			maxLength = 255;
			OperationBuilder<AddColumnOperation> operationBuilder = table.Column<string>("NVARCHAR2(255)", null, maxLength);
			maxLength = 255;
			OperationBuilder<AddColumnOperation> tag_name = table.Column<string>("NVARCHAR2(255)", null, maxLength);
			maxLength = 255;
			OperationBuilder<AddColumnOperation> tag_description = table.Column<string>("NVARCHAR2(255)", null, maxLength);
			OperationBuilder<AddColumnOperation> dynamic_params = table.Column<string>("json(2000)");
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("datetime(0)");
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
				@operator = table.Column<string>("NVARCHAR2(255)", null, maxLength, rowVersion: false, "operator"),
				type = table.Column<byte>("NUMBER(3)")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_device_log", x => x.id);
		});
		migrationBuilder.CreateTable("login_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("NUMBER(19)").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("datetime(0)");
			int? maxLength = 255;
			return new
			{
				id = id,
				record_time = record_time,
				@operator = table.Column<string>("NVARCHAR2(255)", null, maxLength, rowVersion: false, "operator"),
				type = table.Column<byte>("NUMBER(3)")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_login_log", x => x.id);
		});
		migrationBuilder.CreateTable("module_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("NUMBER(19)").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> module_key = table.Column<string>("NVARCHAR2(255)", null, maxLength);
			OperationBuilder<AddColumnOperation> target = table.Column<string>("NVARCHAR2(2000)");
			OperationBuilder<AddColumnOperation> dynamic_params = table.Column<string>("json(2000)");
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("datetime(0)");
			maxLength = 255;
			return new
			{
				id = id,
				module_key = module_key,
				target = target,
				dynamic_params = dynamic_params,
				record_time = record_time,
				@operator = table.Column<string>("NVARCHAR2(255)", null, maxLength, rowVersion: false, "operator"),
				type = table.Column<byte>("NUMBER(3)")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_module_log", x => x.id);
		});
		migrationBuilder.CreateTable("organization", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("RAW(16)");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("NVARCHAR2(255)", null, maxLength);
			OperationBuilder<AddColumnOperation> parent_id = table.Column<Guid>("RAW(16)");
			OperationBuilder<AddColumnOperation> role_id = table.Column<Guid>("RAW(16)");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				parent_id = parent_id,
				role_id = role_id,
				description = table.Column<string>("NVARCHAR2(255)", null, maxLength),
				sort = table.Column<int>("NUMBER(10)"),
				update_time = table.Column<DateTime>("TIMESTAMP(7)")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_organization", x => x.id);
		});
		migrationBuilder.CreateTable("role_claims", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("NUMBER(10)").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
			claim_type = table.Column<string>("NVARCHAR2(450)"),
			claim_value = table.Column<string>("NVARCHAR2(2000)"),
			type = table.Column<byte>("NUMBER(3)"),
			role_id = table.Column<Guid>("RAW(16)")
		}, null, table =>
		{
			table.PrimaryKey("pk_role_claims", x => x.id);
		});
		migrationBuilder.CreateTable("roles", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("RAW(16)");
			OperationBuilder<AddColumnOperation> name = table.Column<string>("NVARCHAR2(450)");
			int? maxLength = 255;
			return new
			{
				id = id,
				name = name,
				remark = table.Column<string>("NVARCHAR2(255)", null, maxLength),
				sort = table.Column<int>("NUMBER(10)"),
				update_time = table.Column<DateTime>("TIMESTAMP(7)"),
				normalized_name = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
				concurrency_stamp = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true)
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_roles", x => x.id);
		});
		migrationBuilder.CreateTable("user_claims", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("NUMBER(10)").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
			claim_type = table.Column<string>("NVARCHAR2(450)"),
			claim_value = table.Column<string>("NVARCHAR2(2000)"),
			user_id = table.Column<Guid>("RAW(16)")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_claims", x => x.id);
		});
		migrationBuilder.CreateTable("user_logins", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("RAW(16)"),
			login_provider = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
			provider_key = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
			provider_display_name = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true)
		}, null, table =>
		{
			table.PrimaryKey("pk_user_logins", x => x.user_id);
		});
		migrationBuilder.CreateTable("user_roles", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("RAW(16)"),
			role_id = table.Column<Guid>("RAW(16)")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
		});
		migrationBuilder.CreateTable("user_tokens", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("RAW(16)"),
			login_provider = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
			name = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
			value = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true)
		}, null, table =>
		{
			table.PrimaryKey("pk_user_tokens", x => x.user_id);
		});
		migrationBuilder.CreateTable("users", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("RAW(16)");
			OperationBuilder<AddColumnOperation> user_name = table.Column<string>("NVARCHAR2(450)");
			int? maxLength = 255;
			return new
			{
				id = id,
				user_name = user_name,
				name = table.Column<string>("NVARCHAR2(255)", null, maxLength),
				organization_id = table.Column<Guid>("RAW(16)"),
				sort = table.Column<int>("NUMBER(10)"),
				update_time = table.Column<DateTime>("TIMESTAMP(7)"),
				normalized_user_name = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
				email = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
				normalized_email = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
				email_confirmed = table.Column<bool>("NUMBER(1)"),
				password_hash = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
				security_stamp = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
				concurrency_stamp = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
				phone_number = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true),
				phone_number_confirmed = table.Column<bool>("NUMBER(1)"),
				two_factor_enabled = table.Column<bool>("NUMBER(1)"),
				lockout_end = table.Column<DateTimeOffset>("TIMESTAMP(7) WITH TIME ZONE", null, null, rowVersion: false, null, nullable: true),
				lockout_enabled = table.Column<bool>("NUMBER(1)"),
				access_failed_count = table.Column<int>("NUMBER(10)")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_users", x => x.id);
		});
		migrationBuilder.InsertData("roles", new string[7] { "id", "concurrency_stamp", "name", "normalized_name", "remark", "sort", "update_time" }, new object[7]
		{
			new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
			"f0116152-4387-418a-a87d-dbc923465547",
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
		modelBuilder.HasAnnotation("ProductVersion", "6.0.11").HasAnnotation("Relational:MaxIdentifierLength", 128);
		modelBuilder.UseIdentityColumns(1L);
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("id");
			b.Property<string>("ConcurrencyStamp").HasColumnType("NVARCHAR2(2000)").HasColumnName("concurrency_stamp");
			b.Property<string>("Name").IsRequired().HasColumnType("NVARCHAR2(450)")
				.HasColumnName("name");
			b.Property<string>("NormalizedName").HasColumnType("NVARCHAR2(2000)").HasColumnName("normalized_name");
			b.Property<string>("Remark").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("remark");
			b.Property<int>("Sort").HasColumnType("NUMBER(10)").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_roles");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_roles_name");
			b.ToTable("roles", (string?)null);
			b.HasData(new
			{
				Id = new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
				ConcurrencyStamp = "f0116152-4387-418a-a87d-dbc923465547",
				Name = "Tourist",
				NormalizedName = "TOURIST",
				Remark = "",
				Sort = 1,
				UpdateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			});
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSRoleClaim", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(10)")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<string>("ClaimType").IsRequired().HasColumnType("NVARCHAR2(450)")
				.HasColumnName("claim_type");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("NVARCHAR2(2000)")
				.HasColumnName("claim_value");
			b.Property<Guid>("RoleId").HasColumnType("RAW(16)").HasColumnName("role_id");
			b.Property<byte>("Type").HasColumnType("NUMBER(3)").HasColumnName("type");
			b.HasKey("Id").HasName("pk_role_claims");
			b.HasIndex("RoleId", "ClaimType").IsUnique().HasDatabaseName("ix_role_claims_role_id_claim_type");
			b.ToTable("role_claims", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUser", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("id");
			b.Property<int>("AccessFailedCount").HasColumnType("NUMBER(10)").HasColumnName("access_failed_count");
			b.Property<string>("ConcurrencyStamp").HasColumnType("NVARCHAR2(2000)").HasColumnName("concurrency_stamp");
			b.Property<string>("Email").HasColumnType("NVARCHAR2(2000)").HasColumnName("email");
			b.Property<bool>("EmailConfirmed").HasColumnType("NUMBER(1)").HasColumnName("email_confirmed");
			b.Property<bool>("LockoutEnabled").HasColumnType("NUMBER(1)").HasColumnName("lockout_enabled");
			b.Property<DateTimeOffset?>("LockoutEnd").HasColumnType("TIMESTAMP(7) WITH TIME ZONE").HasColumnName("lockout_end");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("name");
			b.Property<string>("NormalizedEmail").HasColumnType("NVARCHAR2(2000)").HasColumnName("normalized_email");
			b.Property<string>("NormalizedUserName").HasColumnType("NVARCHAR2(2000)").HasColumnName("normalized_user_name");
			b.Property<Guid>("OrganizationId").HasColumnType("RAW(16)").HasColumnName("organization_id");
			b.Property<string>("PasswordHash").HasColumnType("NVARCHAR2(2000)").HasColumnName("password_hash");
			b.Property<string>("PhoneNumber").HasColumnType("NVARCHAR2(2000)").HasColumnName("phone_number");
			b.Property<bool>("PhoneNumberConfirmed").HasColumnType("NUMBER(1)").HasColumnName("phone_number_confirmed");
			b.Property<string>("SecurityStamp").HasColumnType("NVARCHAR2(2000)").HasColumnName("security_stamp");
			b.Property<int>("Sort").HasColumnType("NUMBER(10)").HasColumnName("sort");
			b.Property<bool>("TwoFactorEnabled").HasColumnType("NUMBER(1)").HasColumnName("two_factor_enabled");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time");
			b.Property<string>("UserName").IsRequired().HasColumnType("NVARCHAR2(450)")
				.HasColumnName("user_name");
			b.HasKey("Id").HasName("pk_users");
			b.HasIndex("UserName").IsUnique().HasDatabaseName("ix_users_user_name");
			b.ToTable("users", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaim", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(10)")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<string>("ClaimType").IsRequired().HasColumnType("NVARCHAR2(450)")
				.HasColumnName("claim_type");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("NVARCHAR2(2000)")
				.HasColumnName("claim_value");
			b.Property<Guid>("UserId").HasColumnType("RAW(16)").HasColumnName("user_id");
			b.HasKey("Id").HasName("pk_user_claims");
			b.HasIndex("UserId", "ClaimType").IsUnique().HasDatabaseName("ix_user_claims_user_id_claim_type");
			b.ToTable("user_claims", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaimDefinition", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("id");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("name");
			b.Property<string>("OptionsValue").IsRequired().HasColumnType("json(2000)")
				.HasColumnName("options_value");
			b.Property<int>("Sort").HasColumnType("NUMBER(10)").HasColumnName("sort");
			b.Property<string>("Tips").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("tips");
			b.Property<byte>("Type").HasColumnType("NUMBER(3)").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_cms_user_claim_definition");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_cms_user_claim_definition_name");
			b.ToTable("cms_user_claim_definition", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserLogin", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("user_id");
			b.Property<string>("LoginProvider").HasColumnType("NVARCHAR2(2000)").HasColumnName("login_provider");
			b.Property<string>("ProviderDisplayName").HasColumnType("NVARCHAR2(2000)").HasColumnName("provider_display_name");
			b.Property<string>("ProviderKey").HasColumnType("NVARCHAR2(2000)").HasColumnName("provider_key");
			b.HasKey("UserId").HasName("pk_user_logins");
			b.ToTable("user_logins", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").HasColumnType("RAW(16)").HasColumnName("user_id");
			b.Property<Guid>("RoleId").HasColumnType("RAW(16)").HasColumnName("role_id");
			b.HasKey("UserId", "RoleId").HasName("pk_user_roles");
			b.ToTable("user_roles", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserToken", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("user_id");
			b.Property<string>("LoginProvider").HasColumnType("NVARCHAR2(2000)").HasColumnName("login_provider");
			b.Property<string>("Name").HasColumnType("NVARCHAR2(2000)").HasColumnName("name");
			b.Property<string>("Value").HasColumnType("NVARCHAR2(2000)").HasColumnName("value");
			b.HasKey("UserId").HasName("pk_user_tokens");
			b.ToTable("user_tokens", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.DeviceLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(19)")
				.HasColumnName("id");
			b.Property<long>("Id").UseIdentityColumn(1L);
			b.Property<string>("Device").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("device");
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json(2000)")
				.HasColumnName("dynamic_params");
			b.Property<string>("Group").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("group");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("operator");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time");
			b.Property<string>("TagDescription").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("tag_description");
			b.Property<string>("TagName").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("tag_name");
			b.Property<byte>("Type").HasColumnType("NUMBER(3)").HasColumnName("type");
			b.HasKey("Id").HasName("pk_device_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_device_log_record_time");
			b.ToTable("device_log", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.LoginLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(19)")
				.HasColumnName("id");
			b.Property<long>("Id").UseIdentityColumn(1L);
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("operator");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time");
			b.Property<byte>("Type").HasColumnType("NUMBER(3)").HasColumnName("type");
			b.HasKey("Id").HasName("pk_login_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_login_log_record_time");
			b.ToTable("login_log", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.ModuleLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(19)")
				.HasColumnName("id");
			b.Property<long>("Id").UseIdentityColumn(1L);
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json(2000)")
				.HasColumnName("dynamic_params");
			b.Property<string>("ModuleKey").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("module_key");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("operator");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time");
			b.Property<string>("Target").IsRequired().HasColumnType("NVARCHAR2(2000)")
				.HasColumnName("target");
			b.Property<byte>("Type").HasColumnType("NUMBER(3)").HasColumnName("type");
			b.HasKey("Id").HasName("pk_module_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_module_log_record_time");
			b.ToTable("module_log", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.Organization", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("id");
			b.Property<string>("Description").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("description");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("name");
			b.Property<Guid>("ParentId").HasColumnType("RAW(16)").HasColumnName("parent_id");
			b.Property<Guid>("RoleId").HasColumnType("RAW(16)").HasColumnName("role_id");
			b.Property<int>("Sort").HasColumnType("NUMBER(10)").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_organization");
			b.HasIndex("Name", "ParentId").IsUnique().HasDatabaseName("ix_organization_name_parent_id");
			b.ToTable("organization", (string?)null);
		});
	}
}
