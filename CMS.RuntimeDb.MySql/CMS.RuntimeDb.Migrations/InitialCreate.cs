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
[Migration("20220507060844_InitialCreate")]
public class InitialCreate : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AlterDatabase().Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("cms_user_claim_definition", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(255)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> type = table.Column<byte>("tinyint unsigned");
			OperationBuilder<AddColumnOperation> options_value = table.Column<string>("json").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				type = type,
				options_value = options_value,
				tips = table.Column<string>("varchar(255)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4"),
				sort = table.Column<int>("int"),
				update_time = table.Column<DateTime>("datetime(6)")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_cms_user_claim_definition", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("device_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> device = table.Column<string>("varchar(255)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			OperationBuilder<AddColumnOperation> operationBuilder = table.Column<string>("varchar(255)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			OperationBuilder<AddColumnOperation> tag_name = table.Column<string>("varchar(255)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			OperationBuilder<AddColumnOperation> tag_description = table.Column<string>("varchar(255)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> dynamic_params = table.Column<string>("json").Annotation("MySql:CharSet", "utf8mb4");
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
				@operator = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, "operator").Annotation("MySql:CharSet", "utf8mb4"),
				type = table.Column<byte>("tinyint unsigned")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_device_log", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("login_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("datetime(0)");
			int? maxLength = 255;
			return new
			{
				id = id,
				record_time = record_time,
				@operator = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, "operator").Annotation("MySql:CharSet", "utf8mb4"),
				type = table.Column<byte>("tinyint unsigned")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_login_log", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("module_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> module_key = table.Column<string>("varchar(255)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> target = table.Column<string>("longtext").Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> dynamic_params = table.Column<string>("json").Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("datetime(0)");
			maxLength = 255;
			return new
			{
				id = id,
				module_key = module_key,
				target = target,
				dynamic_params = dynamic_params,
				record_time = record_time,
				@operator = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, "operator").Annotation("MySql:CharSet", "utf8mb4"),
				type = table.Column<byte>("tinyint unsigned")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_module_log", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("organization", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(255)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> parent_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci");
			OperationBuilder<AddColumnOperation> role_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				parent_id = parent_id,
				role_id = role_id,
				description = table.Column<string>("varchar(255)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4"),
				sort = table.Column<int>("int"),
				update_time = table.Column<DateTime>("datetime(6)")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_organization", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("role_claims", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("int").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
			claim_type = table.Column<string>("varchar(255)").Annotation("MySql:CharSet", "utf8mb4"),
			claim_value = table.Column<string>("longtext").Annotation("MySql:CharSet", "utf8mb4"),
			type = table.Column<byte>("tinyint unsigned"),
			role_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci")
		}, null, table =>
		{
			table.PrimaryKey("pk_role_claims", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("roles", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci");
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(255)").Annotation("MySql:CharSet", "utf8mb4");
			int? maxLength = 255;
			return new
			{
				id = id,
				name = name,
				remark = table.Column<string>("varchar(255)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4"),
				sort = table.Column<int>("int"),
				update_time = table.Column<DateTime>("datetime(6)"),
				normalized_name = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
				concurrency_stamp = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_roles", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("user_claims", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("int").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
			claim_type = table.Column<string>("varchar(255)").Annotation("MySql:CharSet", "utf8mb4"),
			claim_value = table.Column<string>("longtext").Annotation("MySql:CharSet", "utf8mb4"),
			user_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_claims", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("user_logins", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci"),
			login_provider = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
			provider_key = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
			provider_display_name = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_logins", x => x.user_id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("user_roles", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci"),
			role_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("user_tokens", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci"),
			login_provider = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
			name = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
			value = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_tokens", x => x.user_id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("users", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci");
			OperationBuilder<AddColumnOperation> user_name = table.Column<string>("varchar(255)").Annotation("MySql:CharSet", "utf8mb4");
			int? maxLength = 255;
			return new
			{
				id = id,
				user_name = user_name,
				name = table.Column<string>("varchar(255)", null, maxLength).Annotation("MySql:CharSet", "utf8mb4"),
				organization_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci"),
				sort = table.Column<int>("int"),
				update_time = table.Column<DateTime>("datetime(6)"),
				normalized_user_name = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
				email = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
				normalized_email = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
				email_confirmed = table.Column<bool>("tinyint(1)"),
				password_hash = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
				security_stamp = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
				concurrency_stamp = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
				phone_number = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
				phone_number_confirmed = table.Column<bool>("tinyint(1)"),
				two_factor_enabled = table.Column<bool>("tinyint(1)"),
				lockout_end = table.Column<DateTimeOffset>("datetime(6)", null, null, rowVersion: false, null, nullable: true),
				lockout_enabled = table.Column<bool>("tinyint(1)"),
				access_failed_count = table.Column<int>("int")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_users", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.InsertData("roles", new string[7] { "id", "concurrency_stamp", "name", "normalized_name", "remark", "sort", "update_time" }, new object[7]
		{
			new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
			"d97be976-bd67-4275-a493-4913ec59ce45",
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
		modelBuilder.HasAnnotation("ProductVersion", "6.0.1").HasAnnotation("Relational:MaxIdentifierLength", 64);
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
				ConcurrencyStamp = "d97be976-bd67-4275-a493-4913ec59ce45",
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
	}
}
