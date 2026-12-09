using System;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.RuntimeDb.Postgres.Migrations;

[DbContext(typeof(RuntimeDbContext))]
[Migration("20250826060546_2.34.1")]
public class _2341 : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		int? maxLength = 255;
		Type typeFromHandle = typeof(string);
		int? oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("real_time_render_signal", "curve_group", "character varying(255)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "character varying(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "实时绘制信号", "实时绘制信号");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 5;
		migrationBuilder.AlterColumn<string>("real_time_render_freq_unit", "curve_group", "character varying(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(5)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "实时绘制频率-单位", "实时绘制频率-单位");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("real_time_config_enabled", "curve_group", "boolean", null, null, rowVersion: false, null, nullable: false, true, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, true, null, null, null, null, "实时设置是否生效", "实时设置是否生效");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("real_time_clear_signal", "curve_group", "character varying(255)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "character varying(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "实时清除信号", "实时清除信号");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve_group", "character varying(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称", "名称");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("tag_name", "curve_business_label", "character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量名", "变量名");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve_business_label", "character varying(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称", "名称");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve_analysis", "character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "分析名", "分析名");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("tag_name", "curve", "character varying(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量名", "变量名");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve", "character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称", "名称");
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		int? maxLength = 50;
		Type typeFromHandle = typeof(string);
		int? oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("real_time_render_signal", "curve_group", "character varying(50)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "character varying(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "实时绘制信号", "实时绘制信号");
		oldMaxLength = 5;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("real_time_render_freq_unit", "curve_group", "character varying(5)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "实时绘制频率-单位", "实时绘制频率-单位");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("real_time_config_enabled", "curve_group", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, true, null, null, typeFromHandle, "boolean", null, null, oldRowVersion: false, oldNullable: false, true, null, null, null, null, "实时设置是否生效", "实时设置是否生效");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("real_time_clear_signal", "curve_group", "character varying(50)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "character varying(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "实时清除信号", "实时清除信号");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "curve_group", "character varying(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称", "名称");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_name", "curve_business_label", "character varying(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量名", "变量名");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "curve_business_label", "character varying(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称", "名称");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "curve_analysis", "character varying(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "分析名", "分析名");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_name", "curve", "character varying(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量名", "变量名");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "curve", "character varying(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "character varying(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称", "名称");
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "6.0.36").HasAnnotation("Relational:MaxIdentifierLength", 63);
		modelBuilder.UseIdentityByDefaultColumns();
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("ConcurrencyStamp").HasColumnType("text").HasColumnName("concurrency_stamp")
				.HasComment("乐观锁");
			b.Property<string>("Name").IsRequired().HasMaxLength(191)
				.HasColumnType("character varying(191)")
				.HasColumnName("name")
				.HasComment("角色名");
			b.Property<string>("NormalizedName").HasColumnType("text").HasColumnName("normalized_name")
				.HasComment("角色名字");
			b.Property<string>("Remark").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("remark")
				.HasComment("备注");
			b.Property<int>("Sort").HasColumnType("integer").HasColumnName("sort")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新时间");
			b.HasKey("Id").HasName("pk_roles");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_roles_name");
			b.ToTable("roles", (string?)null);
			b.HasComment("角色");
			b.HasData(new
			{
				Id = new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
				ConcurrencyStamp = "79a6dfb3-cd78-4a93-859a-a497bb8ce9e8",
				Name = "Tourist",
				NormalizedName = "TOURIST",
				Remark = "",
				Sort = 1,
				UpdateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			});
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSRoleClaim", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityByDefaultColumn();
			b.Property<string>("ClaimType").IsRequired().HasMaxLength(191)
				.HasColumnType("character varying(191)")
				.HasColumnName("claim_type")
				.HasComment("权限类型");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("text")
				.HasColumnName("claim_value")
				.HasComment("权限值");
			b.Property<Guid>("RoleId").HasColumnType("uuid").HasColumnName("role_id");
			b.Property<byte>("Type").HasColumnType("smallint").HasColumnName("type")
				.HasComment("授权类型");
			b.HasKey("Id").HasName("pk_role_claims");
			b.HasIndex("RoleId", "ClaimType").IsUnique().HasDatabaseName("ix_role_claims_role_id_claim_type");
			b.ToTable("role_claims", (string?)null);
			b.HasComment("角色权限");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUser", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("AccessFailedCount").HasColumnType("integer").HasColumnName("access_failed_count")
				.HasComment("登录失败次数");
			b.Property<string>("CardNumber").HasColumnType("text").HasColumnName("card_number")
				.HasComment("卡号.");
			b.Property<string>("ConcurrencyStamp").HasColumnType("text").HasColumnName("concurrency_stamp")
				.HasComment("并发乐观锁");
			b.Property<string>("Email").HasColumnType("text").HasColumnName("email")
				.HasComment("邮件");
			b.Property<bool>("EmailConfirmed").HasColumnType("boolean").HasColumnName("email_confirmed")
				.HasComment("邮件确认");
			b.Property<string>("ExtraProperties").HasColumnType("text").HasColumnName("extra_properties")
				.HasComment("扩展属性.");
			b.Property<bool>("HasUpdatePassword").HasColumnType("boolean").HasColumnName("has_update_password")
				.HasComment("是否已经更新密码，用于处理首次登录强制修改密码");
			b.Property<DateTime?>("LockTime").HasColumnType("timestamp with time zone").HasColumnName("lock_time")
				.HasComment("锁定时间");
			b.Property<bool>("Locked").HasColumnType("boolean").HasColumnName("locked")
				.HasComment("是否锁定");
			b.Property<bool>("LockoutEnabled").HasColumnType("boolean").HasColumnName("lockout_enabled")
				.HasComment("是否锁定用户");
			b.Property<DateTimeOffset?>("LockoutEnd").HasColumnType("timestamp with time zone").HasColumnName("lockout_end")
				.HasComment("锁住用户什么时候截至");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("name")
				.HasComment("姓名");
			b.Property<string>("NormalizedEmail").HasColumnType("text").HasColumnName("normalized_email")
				.HasComment("邮箱地址");
			b.Property<string>("NormalizedUserName").HasColumnType("text").HasColumnName("normalized_user_name")
				.HasComment("用户名");
			b.Property<Guid>("OrganizationId").HasColumnType("uuid").HasColumnName("organization_id")
				.HasComment("组织架构Id，一个用户只关联一个");
			b.Property<string>("PasswordHash").HasColumnType("text").HasColumnName("password_hash")
				.HasComment("密码的hash");
			b.Property<DateTime?>("PasswordUpdateTime").HasColumnType("timestamp with time zone").HasColumnName("password_update_time")
				.HasComment("密码更新时间，用于处理密码过期，创建用户或者修改密码时更新");
			b.Property<string>("PhoneNumber").HasColumnType("text").HasColumnName("phone_number")
				.HasComment("手机号");
			b.Property<bool>("PhoneNumberConfirmed").HasColumnType("boolean").HasColumnName("phone_number_confirmed")
				.HasComment("手机是否已确认");
			b.Property<string>("SecurityStamp").HasColumnType("text").HasColumnName("security_stamp")
				.HasComment("乐观锁");
			b.Property<int>("Sort").HasColumnType("integer").HasColumnName("sort")
				.HasComment("排序");
			b.Property<bool>("TwoFactorEnabled").HasColumnType("boolean").HasColumnName("two_factor_enabled")
				.HasComment("双因素工厂是否启用");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新时间");
			b.Property<string>("UserName").IsRequired().HasMaxLength(191)
				.HasColumnType("character varying(191)")
				.HasColumnName("user_name")
				.HasComment("用户名");
			b.HasKey("Id").HasName("pk_users");
			b.HasIndex("UserName").IsUnique().HasDatabaseName("ix_users_user_name");
			b.ToTable("users", (string?)null);
			b.HasComment("用户信息");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaim", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityByDefaultColumn();
			b.Property<string>("ClaimType").IsRequired().HasMaxLength(191)
				.HasColumnType("character varying(191)")
				.HasColumnName("claim_type")
				.HasComment("权限类型");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("text")
				.HasColumnName("claim_value")
				.HasComment("权限值");
			b.Property<Guid>("UserId").HasColumnType("uuid").HasColumnName("user_id")
				.HasComment("对应的用户id");
			b.HasKey("Id").HasName("pk_user_claims");
			b.HasIndex("UserId", "ClaimType").IsUnique().HasDatabaseName("ix_user_claims_user_id_claim_type");
			b.ToTable("user_claims", (string?)null);
			b.HasComment("用户字段值");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaimDefinition", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("Name").IsRequired().HasMaxLength(191)
				.HasColumnType("character varying(191)")
				.HasColumnName("name")
				.HasComment("字段名");
			b.Property<string>("OptionsValue").IsRequired().HasMaxLength(65535)
				.HasColumnType("character varying(65535)")
				.HasColumnName("options_value")
				.HasComment("Options类型的选项");
			b.Property<int>("Sort").HasColumnType("integer").HasColumnName("sort")
				.HasComment("排序");
			b.Property<string>("Tips").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("tips")
				.HasComment("提示");
			b.Property<byte>("Type").HasColumnType("smallint").HasColumnName("type")
				.HasComment("字段类型");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新时间");
			b.HasKey("Id").HasName("pk_cms_user_claim_definition");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_cms_user_claim_definition_name");
			b.ToTable("cms_user_claim_definition", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserLogin", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("uuid")
				.HasColumnName("user_id")
				.HasComment("用户id");
			b.Property<string>("LoginProvider").IsRequired().HasColumnType("text")
				.HasColumnName("login_provider")
				.HasComment("登录提供者");
			b.Property<string>("ProviderDisplayName").IsRequired().HasColumnType("text")
				.HasColumnName("provider_display_name")
				.HasComment("登录提供者显示名字");
			b.Property<string>("ProviderKey").IsRequired().HasColumnType("text")
				.HasColumnName("provider_key")
				.HasComment("提供者的键");
			b.HasKey("UserId").HasName("pk_user_logins");
			b.ToTable("user_logins", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").HasColumnType("uuid").HasColumnName("user_id")
				.HasComment("用户id");
			b.Property<Guid>("RoleId").HasColumnType("uuid").HasColumnName("role_id")
				.HasComment("角色id");
			b.HasKey("UserId", "RoleId").HasName("pk_user_roles");
			b.ToTable("user_roles", (string?)null);
			b.HasComment("用户角色，一个用户有多个角色");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserToken", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("uuid")
				.HasColumnName("user_id")
				.HasComment("用户id");
			b.Property<string>("LoginProvider").HasColumnType("text").HasColumnName("login_provider")
				.HasComment("登录提供者");
			b.Property<string>("Name").HasColumnType("text").HasColumnName("name")
				.HasComment("token名字");
			b.Property<string>("Value").HasColumnType("text").HasColumnName("value")
				.HasComment("token值");
			b.HasKey("UserId").HasName("pk_user_tokens");
			b.ToTable("user_tokens", (string?)null);
			b.HasComment("用户token表");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.DeviceLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<long>("Id").UseIdentityByDefaultColumn();
			b.Property<string>("Component").HasMaxLength(255).HasColumnType("character varying(255)")
				.HasColumnName("component")
				.HasComment("操作组件");
			b.Property<string>("CurrentTagValue").HasMaxLength(255).HasColumnType("character varying(255)")
				.HasColumnName("current_tag_value")
				.HasComment("变量当前值");
			b.Property<string>("Device").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("device")
				.HasComment("操作设备");
			b.Property<string>("DynamicParams").IsRequired().HasMaxLength(65535)
				.HasColumnType("character varying(65535)")
				.HasColumnName("dynamic_params")
				.HasComment("可变参数，例如变量名");
			b.Property<string>("Event").HasColumnType("text").HasColumnName("event")
				.HasComment("触发的事件");
			b.Property<string>("Group").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("group")
				.HasComment("变量组");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("operator")
				.HasComment("操作者");
			b.Property<string>("Page").HasMaxLength(255).HasColumnType("character varying(255)")
				.HasColumnName("page")
				.HasComment("操作页面");
			b.Property<string>("PreTagValue").HasMaxLength(255).HasColumnType("character varying(255)")
				.HasColumnName("pre_tag_value")
				.HasComment("变量前一值");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time")
				.HasComment("记录时间，设为0是因为精度只需要到秒即可");
			b.Property<int?>("TagDataType").HasColumnType("integer").HasColumnName("tag_data_type")
				.HasComment("变量数据类型");
			b.Property<string>("TagDescription").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("tag_description")
				.HasComment("变量描述");
			b.Property<string>("TagName").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<byte>("Type").HasColumnType("smallint").HasColumnName("type")
				.HasComment("操作类型");
			b.HasKey("Id").HasName("pk_device_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_device_log_record_time");
			b.ToTable("device_log", (string?)null);
			b.HasComment("设备日志");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.Formulas.RuntimeFormula", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id")
				.HasComment("Id");
			b.Property<long>("Id").UseIdentityByDefaultColumn();
			b.Property<string>("DynamicFields").IsRequired().HasColumnType("text")
				.HasColumnName("dynamic_fields")
				.HasComment("配方动态字段");
			b.Property<string>("FormulaSetId").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("formula_set_id")
				.HasComment("配方集Id");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新时间");
			b.Property<string>("UpdaterId").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("updater_id")
				.HasComment("更新人id");
			b.HasKey("Id").HasName("pk_formula");
			b.ToTable("formula", (string?)null);
			b.HasComment("运行时配方实体");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.Formulas.RuntimeFormulaApplyRecord", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id")
				.HasComment("Id");
			b.Property<long>("Id").UseIdentityByDefaultColumn();
			b.Property<long>("FormulaId").HasColumnType("bigint").HasColumnName("formula_id")
				.HasComment("配方id");
			b.Property<string>("FormulaName").IsRequired().HasColumnType("text")
				.HasColumnName("formula_name")
				.HasComment("配方名称");
			b.HasKey("Id").HasName("pk_formula_apply_record");
			b.ToTable("formula_apply_record", (string?)null);
			b.HasComment("配方应用记录");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.LoginLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<long>("Id").UseIdentityByDefaultColumn();
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("operator")
				.HasComment("操作者");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time")
				.HasComment("记录时间，设为0是因为精度只需要到秒即可");
			b.Property<byte>("Type").HasColumnType("smallint").HasColumnName("type")
				.HasComment("操作类型");
			b.HasKey("Id").HasName("pk_login_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_login_log_record_time");
			b.ToTable("login_log", (string?)null);
			b.HasComment("登录日志");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.ModuleLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<long>("Id").UseIdentityByDefaultColumn();
			b.Property<string>("DynamicParams").IsRequired().HasMaxLength(65535)
				.HasColumnType("character varying(65535)")
				.HasColumnName("dynamic_params")
				.HasComment("可变参数");
			b.Property<string>("ModuleKey").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("module_key")
				.HasComment("模块名的key");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("operator")
				.HasComment("操作者");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time")
				.HasComment("记录时间，设为0是因为精度只需要到秒即可");
			b.Property<string>("Target").IsRequired().HasColumnType("text")
				.HasColumnName("target")
				.HasComment("操作对象");
			b.Property<byte>("Type").HasColumnType("smallint").HasColumnName("type")
				.HasComment("操作类型");
			b.HasKey("Id").HasName("pk_module_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_module_log_record_time");
			b.ToTable("module_log", (string?)null);
			b.HasComment("模块日志");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.Organization", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("Description").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("description")
				.HasComment("描述");
			b.Property<string>("Name").IsRequired().HasMaxLength(191)
				.HasColumnType("character varying(191)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<Guid>("ParentId").HasColumnType("uuid").HasColumnName("parent_id")
				.HasComment("上级部门id");
			b.Property<Guid>("RoleId").HasColumnType("uuid").HasColumnName("role_id")
				.HasComment("关联的角色id");
			b.Property<int>("Sort").HasColumnType("integer").HasColumnName("sort")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新时间");
			b.HasKey("Id").HasName("pk_organization");
			b.HasIndex("Name", "ParentId").IsUnique().HasDatabaseName("ix_organization_name_parent_id");
			b.ToTable("organization", (string?)null);
			b.HasComment("组织架构");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.PasswordHistory", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("PasswordHash").IsRequired().HasColumnType("text")
				.HasColumnName("password_hash")
				.HasComment("密码哈希");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新时间");
			b.Property<Guid>("UserId").HasColumnType("uuid").HasColumnName("user_id")
				.HasComment("用户ID");
			b.HasKey("Id").HasName("pk_password_history");
			b.ToTable("password_history", (string?)null);
			b.HasComment("密码历史记录");
		});
		modelBuilder.Entity("CMS.Unit.RuntimeValue.Models.Entities.VarData", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityByDefaultColumn();
			b.Property<DateTime>("CreateTime").HasColumnType("timestamp with time zone").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<string>("ExitClientValue").HasColumnType("text").HasColumnName("exit_client_value")
				.HasComment("客户端退出值");
			b.Property<string>("ExitValue").HasColumnType("text").HasColumnName("exit_value")
				.HasComment("退出值");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_var_data");
			b.ToTable("var_data", (string?)null);
			b.HasComment("变量信息");
		});
		modelBuilder.Entity("CMS.Unit.ScheduledTask.Models.Entities.ScheduledLog", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid")
				.HasColumnName("id")
				.HasComment("主键ID");
			b.Property<long>("Duration").HasColumnType("bigint").HasColumnName("duration")
				.HasComment("持续时长，单位毫秒");
			b.Property<DateTime?>("EndTime").HasColumnType("timestamp with time zone").HasColumnName("end_time")
				.HasComment("结束时间");
			b.Property<bool>("Frequent").HasColumnType("boolean").HasColumnName("frequent")
				.HasComment("是否触发后重复执行的");
			b.Property<Guid>("ScheduledTaskId").HasColumnType("uuid").HasColumnName("scheduled_task_id")
				.HasComment("任务ID");
			b.Property<DateTime>("StartTime").HasColumnType("timestamp with time zone").HasColumnName("start_time")
				.HasComment("开始时间");
			b.Property<bool>("Success").HasColumnType("boolean").HasColumnName("success")
				.HasComment("是否成功执行");
			b.HasKey("Id").HasName("pk_scheduled_logs");
			b.ToTable("scheduled_logs", (string?)null);
			b.HasComment("计划任务执行日志");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.Curve", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityByDefaultColumn();
			b.Property<string>("Color").IsRequired().HasMaxLength(10)
				.HasColumnType("character varying(10)")
				.HasColumnName("color")
				.HasComment("颜色");
			b.Property<DateTime>("CreateTime").HasColumnType("timestamp with time zone").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveGroupId").HasColumnType("integer").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<int>("Partition").HasColumnType("integer").HasColumnName("partition")
				.HasComment("分区");
			b.Property<int>("SortOrder").HasColumnType("integer").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<string>("TagName").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.Property<int>("YAxis").HasColumnType("integer").HasColumnName("y_axis")
				.HasComment("Y轴");
			b.Property<double?>("YAxisMax").HasColumnType("double precision").HasColumnName("y_axis_max")
				.HasComment("Y轴最大值");
			b.Property<double?>("YAxisMin").HasColumnType("double precision").HasColumnName("y_axis_min")
				.HasComment("Y轴最小值");
			b.HasKey("Id").HasName("pk_curve");
			b.ToTable("curve", (string?)null);
			b.HasComment("曲线");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveAnalysis", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityByDefaultColumn();
			b.Property<string>("Configuration").IsRequired().HasColumnType("text")
				.HasColumnName("configuration")
				.HasComment("配置");
			b.Property<DateTime>("CreateTime").HasColumnType("timestamp with time zone").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveId").HasColumnType("integer").HasColumnName("curve_id")
				.HasComment("曲线ID");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("name")
				.HasComment("分析名");
			b.Property<int>("SortOrder").HasColumnType("integer").HasColumnName("sort_order")
				.HasComment("排序号");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_analysis");
			b.ToTable("curve_analysis", (string?)null);
			b.HasComment("曲线分析配置");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveBusinessLabel", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityByDefaultColumn();
			b.Property<DateTime>("CreateTime").HasColumnType("timestamp with time zone").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveGroupId").HasColumnType("integer").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<bool>("IsAttachAnnotation").HasColumnType("boolean").HasColumnName("is_attach_annotation")
				.HasComment("是否附件曲线标注");
			b.Property<bool>("IsHistory").HasColumnType("boolean").HasColumnName("is_history")
				.HasComment("是否历史曲线查询");
			b.Property<bool>("IsRealTime").HasColumnType("boolean").HasColumnName("is_real_time")
				.HasComment("是否实时曲线绘制");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<int>("SortOrder").HasColumnType("integer").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<string>("TagName").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<int>("Type").HasColumnType("integer").HasColumnName("type")
				.HasComment("业务标签类型");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_business_label");
			b.ToTable("curve_business_label", (string?)null);
			b.HasComment("曲线业务标签");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveGroup", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityByDefaultColumn();
			b.Property<DateTime>("CreateTime").HasColumnType("timestamp with time zone").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<string>("RealTimeClearSignal").HasMaxLength(255).HasColumnType("character varying(255)")
				.HasColumnName("real_time_clear_signal")
				.HasComment("实时清除信号");
			b.Property<int>("RealTimeClearSignalRule").HasColumnType("integer").HasColumnName("real_time_clear_signal_rule")
				.HasComment("实时清除信号-判断规则");
			b.Property<bool>("RealTimeConfigEnabled").ValueGeneratedOnAdd().HasColumnType("boolean")
				.HasDefaultValue(true)
				.HasColumnName("real_time_config_enabled")
				.HasComment("实时设置是否生效");
			b.Property<int>("RealTimeRenderFreq").HasColumnType("integer").HasColumnName("real_time_render_freq")
				.HasComment("实时绘制频率-值");
			b.Property<string>("RealTimeRenderFreqUnit").IsRequired().HasMaxLength(50)
				.HasColumnType("character varying(50)")
				.HasColumnName("real_time_render_freq_unit")
				.HasComment("实时绘制频率-单位");
			b.Property<string>("RealTimeRenderSignal").HasMaxLength(255).HasColumnType("character varying(255)")
				.HasColumnName("real_time_render_signal")
				.HasComment("实时绘制信号");
			b.Property<int>("RealTimeRenderSignalRule").HasColumnType("integer").HasColumnName("real_time_render_signal_rule")
				.HasComment("实时绘制信号-判断规则");
			b.Property<bool>("RealTimeSignalEnabled").HasColumnType("boolean").HasColumnName("real_time_signal_enabled")
				.HasComment("启用实时绘制信号/清除信号");
			b.Property<int>("SortOrder").HasColumnType("integer").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_group");
			b.ToTable("curve_group", (string?)null);
			b.HasComment("曲线组");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveGroupTrigger", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityByDefaultColumn();
			b.Property<DateTime>("CreateTime").HasColumnType("timestamp with time zone").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveGroupId").HasColumnType("integer").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<DateTime?>("RealTimeRenderSignalLastTriggerTime").HasColumnType("timestamp with time zone").HasColumnName("real_time_render_signal_last_trigger_time")
				.HasComment("实时绘制信号-上一次触发时间");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_group_trigger");
			b.ToTable("curve_group_trigger", (string?)null);
			b.HasComment("曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖");
		});
	}
}
