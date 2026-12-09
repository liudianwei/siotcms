using System;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.RuntimeDb.Migrations;

[DbContext(typeof(RuntimeDbContext))]
[Migration("20231114010833_AddComment")]
public class AddComment : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AlterTable("var_data", null, "变量信息").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("users", null, "用户信息").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("user_tokens", null, "用户token表").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("user_roles", null, "用户角色，一个用户有多个角色").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("user_claims", null, "用户字段值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("roles", null, "角色").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("role_claims", null, "角色权限").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("organization", null, "组织架构").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("module_log", null, "模块日志").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("login_log", null, "登录日志").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("device_log", null, "设备日志").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("curve_group_trigger", null, "曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("curve_group", null, "曲线组").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("curve_business_label", null, "曲线业务标签").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("curve", null, "曲线").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		Type typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "var_data", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新数据时间");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("exit_value", "var_data", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "退出值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("exit_client_value", "var_data", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "客户端退出值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("create_time", "var_data", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "创建数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "var_data", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("user_name", "users", "varchar(255)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "用户名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "users", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("two_factor_enabled", "users", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "双因素工厂是否启用");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "users", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("security_stamp", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "乐观锁").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("phone_number_confirmed", "users", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "手机是否已确认");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("phone_number", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "手机号").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("password_hash", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "密码的hash").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("organization_id", "users", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "组织架构Id，一个用户只关联一个", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_user_name", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "用户名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_email", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "邮箱地址").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		int? maxLength = 255;
		typeFromHandle = typeof(string);
		int? oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "users", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "姓名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTimeOffset);
		migrationBuilder.AlterColumn<DateTimeOffset>("lockout_end", "users", "datetime(6)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "锁住用户什么时候截至");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("lockout_enabled", "users", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "是否锁定用户");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("email_confirmed", "users", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "邮件确认");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("email", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "邮件").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("concurrency_stamp", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "并发乐观锁").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("access_failed_count", "users", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "登录失败次数");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "users", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("value", "user_tokens", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "token值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("name", "user_tokens", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "token名字").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("login_provider", "user_tokens", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "登录提供者").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_tokens", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "用户id", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("role_id", "user_roles", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "角色id", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_roles", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "用户id", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		migrationBuilder.UpdateData("user_logins", "provider_key", null, "provider_key", "");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("provider_key", "user_logins", "longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "提供者的键").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.UpdateData("user_logins", "provider_display_name", null, "provider_display_name", "");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("provider_display_name", "user_logins", "longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "登录提供者显示名字").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.UpdateData("user_logins", "login_provider", null, "login_provider", "");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("login_provider", "user_logins", "longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "登录提供者").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_logins", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "用户id", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_claims", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "对应的用户id", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_value", "user_claims", "longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "权限值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_type", "user_claims", "varchar(255)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "权限类型").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "user_claims", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "roles", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "roles", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("remark", "roles", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "备注").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_name", "roles", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "角色名字").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("name", "roles", "varchar(255)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "角色名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("concurrency_stamp", "roles", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "乐观锁").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "roles", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "role_claims", "tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "授权类型");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_value", "role_claims", "longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "权限值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_type", "role_claims", "varchar(255)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "权限类型").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "organization", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "organization", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("role_id", "organization", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "关联的角色id", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("parent_id", "organization", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "上级部门id", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "organization", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("description", "organization", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "描述").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "organization", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "module_log", "tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作类型");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("target", "module_log", "longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作对象").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "module_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "module_log", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作者").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("module_key", "module_log", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "模块名的key").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "module_log", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "可变参数").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "module_log", "bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bigint", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "login_log", "tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作类型");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "login_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "login_log", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作者").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "login_log", "bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bigint", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "device_log", "tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作类型");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_name", "device_log", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_description", "device_log", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量描述").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "device_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "device_log", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作者").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("group", "device_log", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量组").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "device_log", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "可变参数，例如变量名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("device", "device_log", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作设备").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "device_log", "bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bigint", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "curve_group_trigger", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新数据时间");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("real_time_render_signal_last_trigger_time", "curve_group_trigger", "datetime(6)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "实时绘制信号-上一次触发时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve_group_trigger", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "曲线组Id");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("create_time", "curve_group_trigger", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "创建数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "curve_group_trigger", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "curve_group", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve_group", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("real_time_signal_enabled", "curve_group", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "启用实时绘制信号/清除信号");
		maxLength = 10;
		typeFromHandle = typeof(int);
		oldMaxLength = 10;
		migrationBuilder.AlterColumn<int>("real_time_render_signal_rule", "curve_group", "int", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "实时绘制信号-判断规则");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("real_time_render_signal", "curve_group", "varchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "varchar(50)", null, maxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "实时绘制信号").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		maxLength = 5;
		typeFromHandle = typeof(string);
		oldMaxLength = 5;
		migrationBuilder.AlterColumn<string>("real_time_render_freq_unit", "curve_group", "varchar(5)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(5)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "实时绘制频率-单位").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		oldMaxLength = 50;
		typeFromHandle = typeof(int);
		maxLength = 50;
		migrationBuilder.AlterColumn<int>("real_time_render_freq", "curve_group", "int", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "实时绘制频率-值");
		maxLength = 10;
		typeFromHandle = typeof(int);
		oldMaxLength = 10;
		migrationBuilder.AlterColumn<int>("real_time_clear_signal_rule", "curve_group", "int", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "实时清除信号-判断规则");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("real_time_clear_signal", "curve_group", "varchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "varchar(50)", null, maxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "实时清除信号").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve_group", "varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("create_time", "curve_group", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "创建数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "curve_group", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "curve_business_label", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("type", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "业务标签类型");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("tag_name", "curve_business_label", "varchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve_business_label", "varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_real_time", "curve_business_label", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "是否实时曲线绘制");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_history", "curve_business_label", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "是否历史曲线查询");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_attach_annotation", "curve_business_label", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "是否附件曲线标注");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "曲线组Id");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("create_time", "curve_business_label", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "创建数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(ushort);
		migrationBuilder.AlterColumn<ushort>("y_axis", "curve", "smallint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "smallint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "Y轴");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "curve", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新数据时间");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("tag_name", "curve", "varchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(ushort);
		migrationBuilder.AlterColumn<ushort>("partition", "curve", "smallint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "smallint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "分区");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve", "varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "曲线组Id");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("create_time", "curve", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "创建数据时间");
		oldMaxLength = 10;
		typeFromHandle = typeof(string);
		maxLength = 10;
		migrationBuilder.AlterColumn<string>("color", "curve", "varchar(10)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(10)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "颜色").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "cms_user_claim_definition", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "cms_user_claim_definition", "tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "字段类型");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("tips", "cms_user_claim_definition", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "提示").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "cms_user_claim_definition", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("options_value", "cms_user_claim_definition", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "Options类型的选项").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "cms_user_claim_definition", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "字段名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "cms_user_claim_definition", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键", null, "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		migrationBuilder.UpdateData("roles", "id", new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"), "concurrency_stamp", "36fc8387-ceb3-4236-8aa0-294b1ca9cba1");
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AlterTable("var_data", null, null, "变量信息").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("users", null, null, "用户信息").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("user_tokens", null, null, "用户token表").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("user_roles", null, null, "用户角色，一个用户有多个角色").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("user_claims", null, null, "用户字段值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("roles", null, null, "角色").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("role_claims", null, null, "角色权限").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("organization", null, null, "组织架构").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("module_log", null, null, "模块日志").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("login_log", null, null, "登录日志").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("device_log", null, null, "设备日志").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("curve_group_trigger", null, null, "曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("curve_group", null, null, "曲线组").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("curve_business_label", null, null, "曲线业务标签").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.AlterTable("curve", null, null, "曲线").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		Type typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "var_data", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新数据时间");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("exit_value", "var_data", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "退出值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("exit_client_value", "var_data", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "客户端退出值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("create_time", "var_data", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "创建数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "var_data", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("user_name", "users", "varchar(255)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "用户名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "users", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("two_factor_enabled", "users", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "双因素工厂是否启用");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "users", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("security_stamp", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "乐观锁").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("phone_number_confirmed", "users", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "手机是否已确认");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("phone_number", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "手机号").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("password_hash", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "密码的hash").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("organization_id", "users", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "组织架构Id，一个用户只关联一个", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_user_name", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "用户名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_email", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "邮箱地址").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		int? maxLength = 255;
		typeFromHandle = typeof(string);
		int? oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "users", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "姓名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTimeOffset);
		migrationBuilder.AlterColumn<DateTimeOffset>("lockout_end", "users", "datetime(6)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "锁住用户什么时候截至");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("lockout_enabled", "users", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "是否锁定用户");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("email_confirmed", "users", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "邮件确认");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("email", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "邮件").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("concurrency_stamp", "users", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "并发乐观锁").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("access_failed_count", "users", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "登录失败次数");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "users", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("value", "user_tokens", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "token值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("name", "user_tokens", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "token名字").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("login_provider", "user_tokens", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "登录提供者").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_tokens", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "用户id", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("role_id", "user_roles", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "角色id", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_roles", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "用户id", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("provider_key", "user_logins", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "提供者的键").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("provider_display_name", "user_logins", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "登录提供者显示名字").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("login_provider", "user_logins", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "登录提供者").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_logins", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "用户id", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_claims", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "对应的用户id", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_value", "user_claims", "longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "权限值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_type", "user_claims", "varchar(255)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "权限类型").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "user_claims", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "roles", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "roles", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("remark", "roles", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "备注").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_name", "roles", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "角色名字").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("name", "roles", "varchar(255)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "角色名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("concurrency_stamp", "roles", "longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "乐观锁").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "roles", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "role_claims", "tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "授权类型");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_value", "role_claims", "longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "权限值").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_type", "role_claims", "varchar(255)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "权限类型").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "organization", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "organization", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("role_id", "organization", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "关联的角色id", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("parent_id", "organization", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "上级部门id", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "organization", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("description", "organization", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "描述").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "organization", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "module_log", "tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作类型");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("target", "module_log", "longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "longtext", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作对象").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "module_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "module_log", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作者").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("module_key", "module_log", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "模块名的key").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "module_log", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "可变参数").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "module_log", "bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bigint", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "login_log", "tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作类型");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "login_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "login_log", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作者").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "login_log", "bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bigint", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "device_log", "tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作类型");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_name", "device_log", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_description", "device_log", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量描述").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "device_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "device_log", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作者").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("group", "device_log", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量组").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "device_log", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "可变参数，例如变量名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("device", "device_log", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作设备").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "device_log", "bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bigint", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "curve_group_trigger", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新数据时间");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("real_time_render_signal_last_trigger_time", "curve_group_trigger", "datetime(6)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "实时绘制信号-上一次触发时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve_group_trigger", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "曲线组Id");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("create_time", "curve_group_trigger", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "创建数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "curve_group_trigger", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "curve_group", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve_group", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("real_time_signal_enabled", "curve_group", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "启用实时绘制信号/清除信号");
		maxLength = 10;
		typeFromHandle = typeof(int);
		oldMaxLength = 10;
		migrationBuilder.AlterColumn<int>("real_time_render_signal_rule", "curve_group", "int", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "实时绘制信号-判断规则");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("real_time_render_signal", "curve_group", "varchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "varchar(50)", null, maxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "实时绘制信号").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		maxLength = 5;
		typeFromHandle = typeof(string);
		oldMaxLength = 5;
		migrationBuilder.AlterColumn<string>("real_time_render_freq_unit", "curve_group", "varchar(5)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(5)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "实时绘制频率-单位").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		oldMaxLength = 50;
		typeFromHandle = typeof(int);
		maxLength = 50;
		migrationBuilder.AlterColumn<int>("real_time_render_freq", "curve_group", "int", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "实时绘制频率-值");
		maxLength = 10;
		typeFromHandle = typeof(int);
		oldMaxLength = 10;
		migrationBuilder.AlterColumn<int>("real_time_clear_signal_rule", "curve_group", "int", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "实时清除信号-判断规则");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("real_time_clear_signal", "curve_group", "varchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "varchar(50)", null, maxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "实时清除信号").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve_group", "varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("create_time", "curve_group", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "创建数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "curve_group", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "curve_business_label", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("type", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "业务标签类型");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("tag_name", "curve_business_label", "varchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve_business_label", "varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_real_time", "curve_business_label", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "是否实时曲线绘制");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_history", "curve_business_label", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "是否历史曲线查询");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_attach_annotation", "curve_business_label", "tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "是否附件曲线标注");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "曲线组Id");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("create_time", "curve_business_label", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "创建数据时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(ushort);
		migrationBuilder.AlterColumn<ushort>("y_axis", "curve", "smallint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "smallint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "Y轴");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "curve", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新数据时间");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("tag_name", "curve", "varchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(ushort);
		migrationBuilder.AlterColumn<ushort>("partition", "curve", "smallint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "smallint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "分区");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve", "varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "曲线组Id");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("create_time", "curve", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "创建数据时间");
		oldMaxLength = 10;
		typeFromHandle = typeof(string);
		maxLength = 10;
		migrationBuilder.AlterColumn<string>("color", "curve", "varchar(10)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(10)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "颜色").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn).OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "cms_user_claim_definition", "datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(6)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "cms_user_claim_definition", "tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint unsigned", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "字段类型");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("tips", "cms_user_claim_definition", "varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "提示").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "cms_user_claim_definition", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("options_value", "cms_user_claim_definition", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "Options类型的选项").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "cms_user_claim_definition", "varchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "varchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "字段名").Annotation("MySql:CharSet", "utf8mb4").OldAnnotation("MySql:CharSet", "utf8mb4");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "cms_user_claim_definition", "char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "char(36)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键", "ascii_general_ci").OldAnnotation("Relational:Collation", "ascii_general_ci");
		migrationBuilder.UpdateData("roles", "id", new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"), "concurrency_stamp", "10595cbb-4efa-4fa3-9967-3e62dffa546d");
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "6.0.16").HasAnnotation("Relational:MaxIdentifierLength", 64);
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("ConcurrencyStamp").HasColumnType("longtext").HasColumnName("concurrency_stamp")
				.HasComment("乐观锁");
			b.Property<string>("Name").IsRequired().HasColumnType("varchar(255)")
				.HasColumnName("name")
				.HasComment("角色名");
			b.Property<string>("NormalizedName").HasColumnType("longtext").HasColumnName("normalized_name")
				.HasComment("角色名字");
			b.Property<string>("Remark").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("remark")
				.HasComment("备注");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新时间");
			b.HasKey("Id").HasName("pk_roles");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_roles_name");
			b.ToTable("roles", (string?)null);
			b.HasComment("角色");
			b.HasData(new
			{
				Id = new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
				ConcurrencyStamp = "36fc8387-ceb3-4236-8aa0-294b1ca9cba1",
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
				.HasColumnName("claim_type")
				.HasComment("权限类型");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("longtext")
				.HasColumnName("claim_value")
				.HasComment("权限值");
			b.Property<Guid>("RoleId").HasColumnType("char(36)").HasColumnName("role_id");
			b.Property<byte>("Type").HasColumnType("tinyint unsigned").HasColumnName("type")
				.HasComment("授权类型");
			b.HasKey("Id").HasName("pk_role_claims");
			b.HasIndex("RoleId", "ClaimType").IsUnique().HasDatabaseName("ix_role_claims_role_id_claim_type");
			b.ToTable("role_claims", (string?)null);
			b.HasComment("角色权限");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUser", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("AccessFailedCount").HasColumnType("int").HasColumnName("access_failed_count")
				.HasComment("登录失败次数");
			b.Property<string>("ConcurrencyStamp").HasColumnType("longtext").HasColumnName("concurrency_stamp")
				.HasComment("并发乐观锁");
			b.Property<string>("Email").HasColumnType("longtext").HasColumnName("email")
				.HasComment("邮件");
			b.Property<bool>("EmailConfirmed").HasColumnType("tinyint(1)").HasColumnName("email_confirmed")
				.HasComment("邮件确认");
			b.Property<bool>("LockoutEnabled").HasColumnType("tinyint(1)").HasColumnName("lockout_enabled")
				.HasComment("是否锁定用户");
			b.Property<DateTimeOffset?>("LockoutEnd").HasColumnType("datetime(6)").HasColumnName("lockout_end")
				.HasComment("锁住用户什么时候截至");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("name")
				.HasComment("姓名");
			b.Property<string>("NormalizedEmail").HasColumnType("longtext").HasColumnName("normalized_email")
				.HasComment("邮箱地址");
			b.Property<string>("NormalizedUserName").HasColumnType("longtext").HasColumnName("normalized_user_name")
				.HasComment("用户名");
			b.Property<Guid>("OrganizationId").HasColumnType("char(36)").HasColumnName("organization_id")
				.HasComment("组织架构Id，一个用户只关联一个");
			b.Property<string>("PasswordHash").HasColumnType("longtext").HasColumnName("password_hash")
				.HasComment("密码的hash");
			b.Property<string>("PhoneNumber").HasColumnType("longtext").HasColumnName("phone_number")
				.HasComment("手机号");
			b.Property<bool>("PhoneNumberConfirmed").HasColumnType("tinyint(1)").HasColumnName("phone_number_confirmed")
				.HasComment("手机是否已确认");
			b.Property<string>("SecurityStamp").HasColumnType("longtext").HasColumnName("security_stamp")
				.HasComment("乐观锁");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort")
				.HasComment("排序");
			b.Property<bool>("TwoFactorEnabled").HasColumnType("tinyint(1)").HasColumnName("two_factor_enabled")
				.HasComment("双因素工厂是否启用");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新时间");
			b.Property<string>("UserName").IsRequired().HasColumnType("varchar(255)")
				.HasColumnName("user_name")
				.HasComment("用户名");
			b.HasKey("Id").HasName("pk_users");
			b.HasIndex("UserName").IsUnique().HasDatabaseName("ix_users_user_name");
			b.ToTable("users", (string?)null);
			b.HasComment("用户信息");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaim", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("ClaimType").IsRequired().HasColumnType("varchar(255)")
				.HasColumnName("claim_type")
				.HasComment("权限类型");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("longtext")
				.HasColumnName("claim_value")
				.HasComment("权限值");
			b.Property<Guid>("UserId").HasColumnType("char(36)").HasColumnName("user_id")
				.HasComment("对应的用户id");
			b.HasKey("Id").HasName("pk_user_claims");
			b.HasIndex("UserId", "ClaimType").IsUnique().HasDatabaseName("ix_user_claims_user_id_claim_type");
			b.ToTable("user_claims", (string?)null);
			b.HasComment("用户字段值");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaimDefinition", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("name")
				.HasComment("字段名");
			b.Property<string>("OptionsValue").IsRequired().HasColumnType("json")
				.HasColumnName("options_value")
				.HasComment("Options类型的选项");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort")
				.HasComment("排序");
			b.Property<string>("Tips").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("tips")
				.HasComment("提示");
			b.Property<byte>("Type").HasColumnType("tinyint unsigned").HasColumnName("type")
				.HasComment("字段类型");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新时间");
			b.HasKey("Id").HasName("pk_cms_user_claim_definition");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_cms_user_claim_definition_name");
			b.ToTable("cms_user_claim_definition", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserLogin", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("user_id")
				.HasComment("用户id");
			b.Property<string>("LoginProvider").IsRequired().HasColumnType("longtext")
				.HasColumnName("login_provider")
				.HasComment("登录提供者");
			b.Property<string>("ProviderDisplayName").IsRequired().HasColumnType("longtext")
				.HasColumnName("provider_display_name")
				.HasComment("登录提供者显示名字");
			b.Property<string>("ProviderKey").IsRequired().HasColumnType("longtext")
				.HasColumnName("provider_key")
				.HasComment("提供者的键");
			b.HasKey("UserId").HasName("pk_user_logins");
			b.ToTable("user_logins", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").HasColumnType("char(36)").HasColumnName("user_id")
				.HasComment("用户id");
			b.Property<Guid>("RoleId").HasColumnType("char(36)").HasColumnName("role_id")
				.HasComment("角色id");
			b.HasKey("UserId", "RoleId").HasName("pk_user_roles");
			b.ToTable("user_roles", (string?)null);
			b.HasComment("用户角色，一个用户有多个角色");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserToken", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("user_id")
				.HasComment("用户id");
			b.Property<string>("LoginProvider").HasColumnType("longtext").HasColumnName("login_provider")
				.HasComment("登录提供者");
			b.Property<string>("Name").HasColumnType("longtext").HasColumnName("name")
				.HasComment("token名字");
			b.Property<string>("Value").HasColumnType("longtext").HasColumnName("value")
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
			b.Property<string>("Device").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("device")
				.HasComment("操作设备");
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json")
				.HasColumnName("dynamic_params")
				.HasComment("可变参数，例如变量名");
			b.Property<string>("Group").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("group")
				.HasComment("变量组");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("operator")
				.HasComment("操作者");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time")
				.HasComment("记录时间，设为0是因为精度只需要到秒即可");
			b.Property<string>("TagDescription").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("tag_description")
				.HasComment("变量描述");
			b.Property<string>("TagName").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<byte>("Type").HasColumnType("tinyint unsigned").HasColumnName("type")
				.HasComment("操作类型");
			b.HasKey("Id").HasName("pk_device_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_device_log_record_time");
			b.ToTable("device_log", (string?)null);
			b.HasComment("设备日志");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.LoginLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("operator")
				.HasComment("操作者");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time")
				.HasComment("记录时间，设为0是因为精度只需要到秒即可");
			b.Property<byte>("Type").HasColumnType("tinyint unsigned").HasColumnName("type")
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
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json")
				.HasColumnName("dynamic_params")
				.HasComment("可变参数");
			b.Property<string>("ModuleKey").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("module_key")
				.HasComment("模块名的key");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("operator")
				.HasComment("操作者");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time")
				.HasComment("记录时间，设为0是因为精度只需要到秒即可");
			b.Property<string>("Target").IsRequired().HasColumnType("longtext")
				.HasColumnName("target")
				.HasComment("操作对象");
			b.Property<byte>("Type").HasColumnType("tinyint unsigned").HasColumnName("type")
				.HasComment("操作类型");
			b.HasKey("Id").HasName("pk_module_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_module_log_record_time");
			b.ToTable("module_log", (string?)null);
			b.HasComment("模块日志");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.Organization", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("Description").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("description")
				.HasComment("描述");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<Guid>("ParentId").HasColumnType("char(36)").HasColumnName("parent_id")
				.HasComment("上级部门id");
			b.Property<Guid>("RoleId").HasColumnType("char(36)").HasColumnName("role_id")
				.HasComment("关联的角色id");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新时间");
			b.HasKey("Id").HasName("pk_organization");
			b.HasIndex("Name", "ParentId").IsUnique().HasDatabaseName("ix_organization_name_parent_id");
			b.ToTable("organization", (string?)null);
			b.HasComment("组织架构");
		});
		modelBuilder.Entity("CMS.Unit.RuntimeValue.Models.Entities.VarData", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<DateTime>("CreateTime").HasColumnType("datetime(6)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<string>("ExitClientValue").HasColumnType("longtext").HasColumnName("exit_client_value")
				.HasComment("客户端退出值");
			b.Property<string>("ExitValue").HasColumnType("longtext").HasColumnName("exit_value")
				.HasComment("退出值");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_var_data");
			b.ToTable("var_data", (string?)null);
			b.HasComment("变量信息");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.Curve", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("Color").IsRequired().HasMaxLength(10)
				.HasColumnType("varchar(10)")
				.HasColumnName("color")
				.HasComment("颜色");
			b.Property<DateTime>("CreateTime").HasColumnType("datetime(6)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveGroupId").HasColumnType("int").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("varchar(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<ushort>("Partition").HasColumnType("smallint unsigned").HasColumnName("partition")
				.HasComment("分区");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("varchar(50)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.Property<ushort>("YAxis").HasColumnType("smallint unsigned").HasColumnName("y_axis")
				.HasComment("Y轴");
			b.HasKey("Id").HasName("pk_curve");
			b.ToTable("curve", (string?)null);
			b.HasComment("曲线");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveBusinessLabel", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<DateTime>("CreateTime").HasColumnType("datetime(6)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveGroupId").HasColumnType("int").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<bool>("IsAttachAnnotation").HasColumnType("tinyint(1)").HasColumnName("is_attach_annotation")
				.HasComment("是否附件曲线标注");
			b.Property<bool>("IsHistory").HasColumnType("tinyint(1)").HasColumnName("is_history")
				.HasComment("是否历史曲线查询");
			b.Property<bool>("IsRealTime").HasColumnType("tinyint(1)").HasColumnName("is_real_time")
				.HasComment("是否实时曲线绘制");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("varchar(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("varchar(50)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<int>("Type").HasColumnType("int").HasColumnName("type")
				.HasComment("业务标签类型");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_business_label");
			b.ToTable("curve_business_label", (string?)null);
			b.HasComment("曲线业务标签");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveGroup", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<DateTime>("CreateTime").HasColumnType("datetime(6)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("varchar(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<string>("RealTimeClearSignal").HasMaxLength(50).HasColumnType("varchar(50)")
				.HasColumnName("real_time_clear_signal")
				.HasComment("实时清除信号");
			b.Property<int>("RealTimeClearSignalRule").HasMaxLength(10).HasColumnType("int")
				.HasColumnName("real_time_clear_signal_rule")
				.HasComment("实时清除信号-判断规则");
			b.Property<int>("RealTimeRenderFreq").HasMaxLength(50).HasColumnType("int")
				.HasColumnName("real_time_render_freq")
				.HasComment("实时绘制频率-值");
			b.Property<string>("RealTimeRenderFreqUnit").IsRequired().HasMaxLength(5)
				.HasColumnType("varchar(5)")
				.HasColumnName("real_time_render_freq_unit")
				.HasComment("实时绘制频率-单位");
			b.Property<string>("RealTimeRenderSignal").HasMaxLength(50).HasColumnType("varchar(50)")
				.HasColumnName("real_time_render_signal")
				.HasComment("实时绘制信号");
			b.Property<int>("RealTimeRenderSignalRule").HasMaxLength(10).HasColumnType("int")
				.HasColumnName("real_time_render_signal_rule")
				.HasComment("实时绘制信号-判断规则");
			b.Property<bool>("RealTimeSignalEnabled").HasColumnType("tinyint(1)").HasColumnName("real_time_signal_enabled")
				.HasComment("启用实时绘制信号/清除信号");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_group");
			b.ToTable("curve_group", (string?)null);
			b.HasComment("曲线组");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveGroupTrigger", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<DateTime>("CreateTime").HasColumnType("datetime(6)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveGroupId").HasColumnType("int").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<DateTime?>("RealTimeRenderSignalLastTriggerTime").HasColumnType("datetime(6)").HasColumnName("real_time_render_signal_last_trigger_time")
				.HasComment("实时绘制信号-上一次触发时间");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_group_trigger");
			b.ToTable("curve_group_trigger", (string?)null);
			b.HasComment("曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖");
		});
	}
}
