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
[Migration("20240528054553_Trend_CurveAnalysis")]
public class Trend_CurveAnalysis : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AlterTable("users", null, "用户信息");
		migrationBuilder.AlterTable("user_tokens", null, "用户token表");
		migrationBuilder.AlterTable("user_roles", null, "用户角色，一个用户有多个角色");
		migrationBuilder.AlterTable("user_claims", null, "用户字段值");
		migrationBuilder.AlterTable("roles", null, "角色");
		migrationBuilder.AlterTable("role_claims", null, "角色权限");
		migrationBuilder.AlterTable("organization", null, "组织架构");
		migrationBuilder.AlterTable("module_log", null, "模块日志");
		migrationBuilder.AlterTable("login_log", null, "登录日志");
		migrationBuilder.AlterTable("device_log", null, "设备日志");
		Type typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("user_name", "users", "NVARCHAR2(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "用户名");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "users", "TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "TIMESTAMP(7)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("two_factor_enabled", "users", "NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "双因素工厂是否启用");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "users", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("security_stamp", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "乐观锁");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("phone_number_confirmed", "users", "NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "手机是否已确认");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("phone_number", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "手机号");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("password_hash", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "密码的hash");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("organization_id", "users", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "组织架构Id，一个用户只关联一个");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_user_name", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "用户名");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_email", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "邮箱地址");
		int? maxLength = 255;
		typeFromHandle = typeof(string);
		int? oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "users", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "姓名");
		typeFromHandle = typeof(DateTimeOffset);
		migrationBuilder.AlterColumn<DateTimeOffset>("lockout_end", "users", "TIMESTAMP(7) WITH TIME ZONE", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "TIMESTAMP(7) WITH TIME ZONE", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "锁住用户什么时候截至");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("lockout_enabled", "users", "NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "是否锁定用户");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("email_confirmed", "users", "NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "邮件确认");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("email", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "邮件");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("concurrency_stamp", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "并发乐观锁");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("access_failed_count", "users", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "登录失败次数");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "users", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("value", "user_tokens", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "token值");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("name", "user_tokens", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "token名字");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("login_provider", "user_tokens", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "登录提供者");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_tokens", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "用户id");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("role_id", "user_roles", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "角色id");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_roles", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "用户id");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("provider_key", "user_logins", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: false, "", null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "提供者的键");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("provider_display_name", "user_logins", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: false, "", null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "登录提供者显示名字");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("login_provider", "user_logins", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: false, "", null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "登录提供者");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_logins", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "用户id");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_claims", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "对应的用户id");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_value", "user_claims", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "权限值");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_type", "user_claims", "NVARCHAR2(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "权限类型");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "user_claims", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1").OldAnnotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "roles", "TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "TIMESTAMP(7)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "roles", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("remark", "roles", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "备注");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_name", "roles", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "角色名字");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("name", "roles", "NVARCHAR2(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "角色名");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("concurrency_stamp", "roles", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "乐观锁");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "roles", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "role_claims", "NUMBER(3)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(3)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "授权类型");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_value", "role_claims", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "权限值");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_type", "role_claims", "NVARCHAR2(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "权限类型");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "organization", "TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "TIMESTAMP(7)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "organization", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("role_id", "organization", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "关联的角色id");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("parent_id", "organization", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "上级部门id");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "organization", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("description", "organization", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "描述");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "organization", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "module_log", "NUMBER(3)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(3)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作类型");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("target", "module_log", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作对象");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "module_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "module_log", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作者");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("module_key", "module_log", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "模块名的key");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "module_log", "json(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "可变参数");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "module_log", "NUMBER(19)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(19)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1").OldAnnotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "login_log", "NUMBER(3)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(3)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作类型");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "login_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "login_log", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作者");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "login_log", "NUMBER(19)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(19)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1").OldAnnotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "device_log", "NUMBER(3)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(3)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作类型");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_name", "device_log", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量名");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_description", "device_log", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量描述");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "device_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "device_log", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作者");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("group", "device_log", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量组");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "device_log", "json(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "可变参数，例如变量名");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("device", "device_log", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作设备");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "device_log", "NUMBER(19)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(19)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1").OldAnnotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "cms_user_claim_definition", "TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "TIMESTAMP(7)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "cms_user_claim_definition", "NUMBER(3)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(3)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "字段类型");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("tips", "cms_user_claim_definition", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "提示");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "cms_user_claim_definition", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("options_value", "cms_user_claim_definition", "json(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "Options类型的选项");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "cms_user_claim_definition", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "字段名");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "cms_user_claim_definition", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键");
		migrationBuilder.CreateTable("curve", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
			OperationBuilder<AddColumnOperation> curve_group_id = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "曲线组Id");
			int? maxLength2 = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("NVARCHAR2(50)", null, maxLength2, rowVersion: false, null, nullable: false, null, null, null, null, "名称");
			maxLength2 = 10;
			OperationBuilder<AddColumnOperation> color = table.Column<string>("NVARCHAR2(10)", null, maxLength2, rowVersion: false, null, nullable: false, null, null, null, null, "颜色");
			maxLength2 = 50;
			return new
			{
				id = id,
				curve_group_id = curve_group_id,
				name = name,
				color = color,
				tag_name = table.Column<string>("NVARCHAR2(50)", null, maxLength2, rowVersion: false, null, nullable: false, null, null, null, null, "变量名"),
				partition = table.Column<int>("NUMBER(5)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "分区"),
				y_axis = table.Column<int>("NUMBER(5)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "Y轴"),
				sort_order = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				create_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
				update_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve", x => x.id);
		}, "曲线");
		migrationBuilder.CreateTable("curve_analysis", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
			OperationBuilder<AddColumnOperation> curve_id = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "曲线ID");
			int? maxLength2 = 50;
			return new
			{
				id = id,
				curve_id = curve_id,
				name = table.Column<string>("NVARCHAR2(50)", null, maxLength2, rowVersion: false, null, nullable: false, null, null, null, null, "分析名"),
				configuration = table.Column<string>("text(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "配置"),
				sort_order = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序号"),
				create_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
				update_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_analysis", x => x.id);
		}, "曲线分析配置");
		migrationBuilder.CreateTable("curve_business_label", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
			OperationBuilder<AddColumnOperation> curve_group_id = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "曲线组Id");
			int? maxLength2 = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("NVARCHAR2(50)", null, maxLength2, rowVersion: false, null, nullable: false, null, null, null, null, "名称");
			maxLength2 = 50;
			return new
			{
				id = id,
				curve_group_id = curve_group_id,
				name = name,
				tag_name = table.Column<string>("NVARCHAR2(50)", null, maxLength2, rowVersion: false, null, nullable: false, null, null, null, null, "变量名"),
				type = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "业务标签类型"),
				is_real_time = table.Column<bool>("NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否实时曲线绘制"),
				is_history = table.Column<bool>("NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否历史曲线查询"),
				is_attach_annotation = table.Column<bool>("NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否附件曲线标注"),
				sort_order = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				create_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
				update_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_business_label", x => x.id);
		}, "曲线业务标签");
		migrationBuilder.CreateTable("curve_group", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
			int? maxLength2 = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("NVARCHAR2(50)", null, maxLength2, rowVersion: false, null, nullable: false, null, null, null, null, "名称");
			OperationBuilder<AddColumnOperation> sort_order = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序");
			maxLength2 = 50;
			OperationBuilder<AddColumnOperation> real_time_render_freq = table.Column<int>("NUMBER(10)", null, maxLength2, rowVersion: false, null, nullable: false, null, null, null, null, "实时绘制频率-值");
			maxLength2 = 5;
			OperationBuilder<AddColumnOperation> real_time_render_freq_unit = table.Column<string>("NVARCHAR2(5)", null, maxLength2, rowVersion: false, null, nullable: false, null, null, null, null, "实时绘制频率-单位");
			OperationBuilder<AddColumnOperation> real_time_signal_enabled = table.Column<bool>("NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "启用实时绘制信号/清除信号");
			maxLength2 = 50;
			OperationBuilder<AddColumnOperation> real_time_render_signal = table.Column<string>("NVARCHAR2(50)", null, maxLength2, rowVersion: false, null, nullable: true, null, null, null, null, "实时绘制信号");
			maxLength2 = 10;
			OperationBuilder<AddColumnOperation> real_time_render_signal_rule = table.Column<int>("NUMBER(10)", null, maxLength2, rowVersion: false, null, nullable: false, null, null, null, null, "实时绘制信号-判断规则");
			maxLength2 = 50;
			OperationBuilder<AddColumnOperation> real_time_clear_signal = table.Column<string>("NVARCHAR2(50)", null, maxLength2, rowVersion: false, null, nullable: true, null, null, null, null, "实时清除信号");
			maxLength2 = 10;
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
				real_time_clear_signal = real_time_clear_signal,
				real_time_clear_signal_rule = table.Column<int>("NUMBER(10)", null, maxLength2, rowVersion: false, null, nullable: false, null, null, null, null, "实时清除信号-判断规则"),
				create_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
				update_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_group", x => x.id);
		}, "曲线组");
		migrationBuilder.CreateTable("curve_group_trigger", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
			curve_group_id = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "曲线组Id"),
			real_time_render_signal_last_trigger_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "实时绘制信号-上一次触发时间"),
			create_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
			update_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_group_trigger", x => x.id);
		}, "曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖");
		migrationBuilder.CreateTable("var_data", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
			exit_value = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "退出值"),
			exit_client_value = table.Column<string>("NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "客户端退出值"),
			create_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
			update_time = table.Column<DateTime>("TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
		}, null, table =>
		{
			table.PrimaryKey("pk_var_data", x => x.id);
		}, "变量信息");
		migrationBuilder.UpdateData("roles", "id", new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"), "concurrency_stamp", "55220fad-f1d8-4348-8f1e-e36fd7bbc9eb");
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("curve");
		migrationBuilder.DropTable("curve_analysis");
		migrationBuilder.DropTable("curve_business_label");
		migrationBuilder.DropTable("curve_group");
		migrationBuilder.DropTable("curve_group_trigger");
		migrationBuilder.DropTable("var_data");
		migrationBuilder.AlterTable("users", null, null, "用户信息");
		migrationBuilder.AlterTable("user_tokens", null, null, "用户token表");
		migrationBuilder.AlterTable("user_roles", null, null, "用户角色，一个用户有多个角色");
		migrationBuilder.AlterTable("user_claims", null, null, "用户字段值");
		migrationBuilder.AlterTable("roles", null, null, "角色");
		migrationBuilder.AlterTable("role_claims", null, null, "角色权限");
		migrationBuilder.AlterTable("organization", null, null, "组织架构");
		migrationBuilder.AlterTable("module_log", null, null, "模块日志");
		migrationBuilder.AlterTable("login_log", null, null, "登录日志");
		migrationBuilder.AlterTable("device_log", null, null, "设备日志");
		Type typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("user_name", "users", "NVARCHAR2(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "用户名");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "users", "TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "TIMESTAMP(7)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("two_factor_enabled", "users", "NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "双因素工厂是否启用");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "users", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("security_stamp", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "乐观锁");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("phone_number_confirmed", "users", "NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "手机是否已确认");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("phone_number", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "手机号");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("password_hash", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "密码的hash");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("organization_id", "users", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "组织架构Id，一个用户只关联一个");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_user_name", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "用户名");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_email", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "邮箱地址");
		int? maxLength = 255;
		typeFromHandle = typeof(string);
		int? oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "users", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "姓名");
		typeFromHandle = typeof(DateTimeOffset);
		migrationBuilder.AlterColumn<DateTimeOffset>("lockout_end", "users", "TIMESTAMP(7) WITH TIME ZONE", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "TIMESTAMP(7) WITH TIME ZONE", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "锁住用户什么时候截至");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("lockout_enabled", "users", "NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "是否锁定用户");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("email_confirmed", "users", "NUMBER(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(1)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "邮件确认");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("email", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "邮件");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("concurrency_stamp", "users", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "并发乐观锁");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("access_failed_count", "users", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "登录失败次数");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "users", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("value", "user_tokens", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "token值");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("name", "user_tokens", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "token名字");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("login_provider", "user_tokens", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "登录提供者");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_tokens", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "用户id");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("role_id", "user_roles", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "角色id");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_roles", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "用户id");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("provider_key", "user_logins", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "提供者的键");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("provider_display_name", "user_logins", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "登录提供者显示名字");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("login_provider", "user_logins", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "登录提供者");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_logins", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "用户id");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("user_id", "user_claims", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "对应的用户id");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_value", "user_claims", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "权限值");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_type", "user_claims", "NVARCHAR2(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "权限类型");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("id", "user_claims", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1").OldAnnotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "roles", "TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "TIMESTAMP(7)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "roles", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("remark", "roles", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "备注");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("normalized_name", "roles", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "角色名字");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("name", "roles", "NVARCHAR2(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "角色名");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("concurrency_stamp", "roles", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "乐观锁");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "roles", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "role_claims", "NUMBER(3)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(3)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "授权类型");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_value", "role_claims", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "权限值");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("claim_type", "role_claims", "NVARCHAR2(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "权限类型");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "organization", "TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "TIMESTAMP(7)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "organization", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("role_id", "organization", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "关联的角色id");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("parent_id", "organization", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "上级部门id");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "organization", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "名称");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("description", "organization", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "描述");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "organization", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "module_log", "NUMBER(3)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(3)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作类型");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("target", "module_log", "NVARCHAR2(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作对象");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "module_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "module_log", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作者");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("module_key", "module_log", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "模块名的key");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "module_log", "json(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "可变参数");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "module_log", "NUMBER(19)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(19)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1").OldAnnotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "login_log", "NUMBER(3)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(3)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作类型");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "login_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "login_log", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作者");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "login_log", "NUMBER(19)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(19)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1").OldAnnotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "device_log", "NUMBER(3)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(3)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作类型");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_name", "device_log", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量名");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_description", "device_log", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量描述");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("record_time", "device_log", "datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime(0)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("operator", "device_log", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作者");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("group", "device_log", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量组");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "device_log", "json(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "可变参数，例如变量名");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("device", "device_log", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作设备");
		typeFromHandle = typeof(long);
		migrationBuilder.AlterColumn<long>("id", "device_log", "NUMBER(19)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(19)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键").Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1").OldAnnotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "cms_user_claim_definition", "TIMESTAMP(7)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "TIMESTAMP(7)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "cms_user_claim_definition", "NUMBER(3)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(3)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "字段类型");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("tips", "cms_user_claim_definition", "NVARCHAR2(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "提示");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "cms_user_claim_definition", "NUMBER(10)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NUMBER(10)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("options_value", "cms_user_claim_definition", "json(2000)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json(2000)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "Options类型的选项");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "cms_user_claim_definition", "NVARCHAR2(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "NVARCHAR2(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "字段名");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "cms_user_claim_definition", "RAW(16)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "RAW(16)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键");
		migrationBuilder.UpdateData("roles", "id", new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"), "concurrency_stamp", "f0116152-4387-418a-a87d-dbc923465547");
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "6.0.16").HasAnnotation("Relational:MaxIdentifierLength", 128);
		modelBuilder.UseIdentityColumns(1L);
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("ConcurrencyStamp").HasColumnType("NVARCHAR2(2000)").HasColumnName("concurrency_stamp")
				.HasComment("乐观锁");
			b.Property<string>("Name").IsRequired().HasColumnType("NVARCHAR2(450)")
				.HasColumnName("name")
				.HasComment("角色名");
			b.Property<string>("NormalizedName").HasColumnType("NVARCHAR2(2000)").HasColumnName("normalized_name")
				.HasComment("角色名字");
			b.Property<string>("Remark").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("remark")
				.HasComment("备注");
			b.Property<int>("Sort").HasColumnType("NUMBER(10)").HasColumnName("sort")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time")
				.HasComment("更新时间");
			b.HasKey("Id").HasName("pk_roles");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_roles_name");
			b.ToTable("roles", (string?)null);
			b.HasComment("角色");
			b.HasData(new
			{
				Id = new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
				ConcurrencyStamp = "55220fad-f1d8-4348-8f1e-e36fd7bbc9eb",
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
				.HasColumnName("claim_type")
				.HasComment("权限类型");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("NVARCHAR2(2000)")
				.HasColumnName("claim_value")
				.HasComment("权限值");
			b.Property<Guid>("RoleId").HasColumnType("RAW(16)").HasColumnName("role_id");
			b.Property<byte>("Type").HasColumnType("NUMBER(3)").HasColumnName("type")
				.HasComment("授权类型");
			b.HasKey("Id").HasName("pk_role_claims");
			b.HasIndex("RoleId", "ClaimType").IsUnique().HasDatabaseName("ix_role_claims_role_id_claim_type");
			b.ToTable("role_claims", (string?)null);
			b.HasComment("角色权限");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUser", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("AccessFailedCount").HasColumnType("NUMBER(10)").HasColumnName("access_failed_count")
				.HasComment("登录失败次数");
			b.Property<string>("ConcurrencyStamp").HasColumnType("NVARCHAR2(2000)").HasColumnName("concurrency_stamp")
				.HasComment("并发乐观锁");
			b.Property<string>("Email").HasColumnType("NVARCHAR2(2000)").HasColumnName("email")
				.HasComment("邮件");
			b.Property<bool>("EmailConfirmed").HasColumnType("NUMBER(1)").HasColumnName("email_confirmed")
				.HasComment("邮件确认");
			b.Property<bool>("LockoutEnabled").HasColumnType("NUMBER(1)").HasColumnName("lockout_enabled")
				.HasComment("是否锁定用户");
			b.Property<DateTimeOffset?>("LockoutEnd").HasColumnType("TIMESTAMP(7) WITH TIME ZONE").HasColumnName("lockout_end")
				.HasComment("锁住用户什么时候截至");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("name")
				.HasComment("姓名");
			b.Property<string>("NormalizedEmail").HasColumnType("NVARCHAR2(2000)").HasColumnName("normalized_email")
				.HasComment("邮箱地址");
			b.Property<string>("NormalizedUserName").HasColumnType("NVARCHAR2(2000)").HasColumnName("normalized_user_name")
				.HasComment("用户名");
			b.Property<Guid>("OrganizationId").HasColumnType("RAW(16)").HasColumnName("organization_id")
				.HasComment("组织架构Id，一个用户只关联一个");
			b.Property<string>("PasswordHash").HasColumnType("NVARCHAR2(2000)").HasColumnName("password_hash")
				.HasComment("密码的hash");
			b.Property<string>("PhoneNumber").HasColumnType("NVARCHAR2(2000)").HasColumnName("phone_number")
				.HasComment("手机号");
			b.Property<bool>("PhoneNumberConfirmed").HasColumnType("NUMBER(1)").HasColumnName("phone_number_confirmed")
				.HasComment("手机是否已确认");
			b.Property<string>("SecurityStamp").HasColumnType("NVARCHAR2(2000)").HasColumnName("security_stamp")
				.HasComment("乐观锁");
			b.Property<int>("Sort").HasColumnType("NUMBER(10)").HasColumnName("sort")
				.HasComment("排序");
			b.Property<bool>("TwoFactorEnabled").HasColumnType("NUMBER(1)").HasColumnName("two_factor_enabled")
				.HasComment("双因素工厂是否启用");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time")
				.HasComment("更新时间");
			b.Property<string>("UserName").IsRequired().HasColumnType("NVARCHAR2(450)")
				.HasColumnName("user_name")
				.HasComment("用户名");
			b.HasKey("Id").HasName("pk_users");
			b.HasIndex("UserName").IsUnique().HasDatabaseName("ix_users_user_name");
			b.ToTable("users", (string?)null);
			b.HasComment("用户信息");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaim", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(10)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<string>("ClaimType").IsRequired().HasColumnType("NVARCHAR2(450)")
				.HasColumnName("claim_type")
				.HasComment("权限类型");
			b.Property<string>("ClaimValue").IsRequired().HasColumnType("NVARCHAR2(2000)")
				.HasColumnName("claim_value")
				.HasComment("权限值");
			b.Property<Guid>("UserId").HasColumnType("RAW(16)").HasColumnName("user_id")
				.HasComment("对应的用户id");
			b.HasKey("Id").HasName("pk_user_claims");
			b.HasIndex("UserId", "ClaimType").IsUnique().HasDatabaseName("ix_user_claims_user_id_claim_type");
			b.ToTable("user_claims", (string?)null);
			b.HasComment("用户字段值");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaimDefinition", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("name")
				.HasComment("字段名");
			b.Property<string>("OptionsValue").IsRequired().HasColumnType("json(2000)")
				.HasColumnName("options_value")
				.HasComment("Options类型的选项");
			b.Property<int>("Sort").HasColumnType("NUMBER(10)").HasColumnName("sort")
				.HasComment("排序");
			b.Property<string>("Tips").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("tips")
				.HasComment("提示");
			b.Property<byte>("Type").HasColumnType("NUMBER(3)").HasColumnName("type")
				.HasComment("字段类型");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time")
				.HasComment("更新时间");
			b.HasKey("Id").HasName("pk_cms_user_claim_definition");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_cms_user_claim_definition_name");
			b.ToTable("cms_user_claim_definition", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserLogin", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("user_id")
				.HasComment("用户id");
			b.Property<string>("LoginProvider").IsRequired().HasColumnType("NVARCHAR2(2000)")
				.HasColumnName("login_provider")
				.HasComment("登录提供者");
			b.Property<string>("ProviderDisplayName").IsRequired().HasColumnType("NVARCHAR2(2000)")
				.HasColumnName("provider_display_name")
				.HasComment("登录提供者显示名字");
			b.Property<string>("ProviderKey").IsRequired().HasColumnType("NVARCHAR2(2000)")
				.HasColumnName("provider_key")
				.HasComment("提供者的键");
			b.HasKey("UserId").HasName("pk_user_logins");
			b.ToTable("user_logins", (string?)null);
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").HasColumnType("RAW(16)").HasColumnName("user_id")
				.HasComment("用户id");
			b.Property<Guid>("RoleId").HasColumnType("RAW(16)").HasColumnName("role_id")
				.HasComment("角色id");
			b.HasKey("UserId", "RoleId").HasName("pk_user_roles");
			b.ToTable("user_roles", (string?)null);
			b.HasComment("用户角色，一个用户有多个角色");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserToken", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("UserId").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("user_id")
				.HasComment("用户id");
			b.Property<string>("LoginProvider").HasColumnType("NVARCHAR2(2000)").HasColumnName("login_provider")
				.HasComment("登录提供者");
			b.Property<string>("Name").HasColumnType("NVARCHAR2(2000)").HasColumnName("name")
				.HasComment("token名字");
			b.Property<string>("Value").HasColumnType("NVARCHAR2(2000)").HasColumnName("value")
				.HasComment("token值");
			b.HasKey("UserId").HasName("pk_user_tokens");
			b.ToTable("user_tokens", (string?)null);
			b.HasComment("用户token表");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.DeviceLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(19)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<long>("Id").UseIdentityColumn(1L);
			b.Property<string>("Device").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("device")
				.HasComment("操作设备");
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json(2000)")
				.HasColumnName("dynamic_params")
				.HasComment("可变参数，例如变量名");
			b.Property<string>("Group").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("group")
				.HasComment("变量组");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("operator")
				.HasComment("操作者");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time")
				.HasComment("记录时间，设为0是因为精度只需要到秒即可");
			b.Property<string>("TagDescription").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("tag_description")
				.HasComment("变量描述");
			b.Property<string>("TagName").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<byte>("Type").HasColumnType("NUMBER(3)").HasColumnName("type")
				.HasComment("操作类型");
			b.HasKey("Id").HasName("pk_device_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_device_log_record_time");
			b.ToTable("device_log", (string?)null);
			b.HasComment("设备日志");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.LoginLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(19)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<long>("Id").UseIdentityColumn(1L);
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("operator")
				.HasComment("操作者");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time")
				.HasComment("记录时间，设为0是因为精度只需要到秒即可");
			b.Property<byte>("Type").HasColumnType("NUMBER(3)").HasColumnName("type")
				.HasComment("操作类型");
			b.HasKey("Id").HasName("pk_login_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_login_log_record_time");
			b.ToTable("login_log", (string?)null);
			b.HasComment("登录日志");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.ModuleLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(19)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<long>("Id").UseIdentityColumn(1L);
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json(2000)")
				.HasColumnName("dynamic_params")
				.HasComment("可变参数");
			b.Property<string>("ModuleKey").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("module_key")
				.HasComment("模块名的key");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("operator")
				.HasComment("操作者");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time")
				.HasComment("记录时间，设为0是因为精度只需要到秒即可");
			b.Property<string>("Target").IsRequired().HasColumnType("NVARCHAR2(2000)")
				.HasColumnName("target")
				.HasComment("操作对象");
			b.Property<byte>("Type").HasColumnType("NUMBER(3)").HasColumnName("type")
				.HasComment("操作类型");
			b.HasKey("Id").HasName("pk_module_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_module_log_record_time");
			b.ToTable("module_log", (string?)null);
			b.HasComment("模块日志");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.Organization", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("RAW(16)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("Description").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("description")
				.HasComment("描述");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("NVARCHAR2(255)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<Guid>("ParentId").HasColumnType("RAW(16)").HasColumnName("parent_id")
				.HasComment("上级部门id");
			b.Property<Guid>("RoleId").HasColumnType("RAW(16)").HasColumnName("role_id")
				.HasComment("关联的角色id");
			b.Property<int>("Sort").HasColumnType("NUMBER(10)").HasColumnName("sort")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time")
				.HasComment("更新时间");
			b.HasKey("Id").HasName("pk_organization");
			b.HasIndex("Name", "ParentId").IsUnique().HasDatabaseName("ix_organization_name_parent_id");
			b.ToTable("organization", (string?)null);
			b.HasComment("组织架构");
		});
		modelBuilder.Entity("CMS.Unit.RuntimeValue.Models.Entities.VarData", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(10)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<DateTime>("CreateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<string>("ExitClientValue").HasColumnType("NVARCHAR2(2000)").HasColumnName("exit_client_value")
				.HasComment("客户端退出值");
			b.Property<string>("ExitValue").HasColumnType("NVARCHAR2(2000)").HasColumnName("exit_value")
				.HasComment("退出值");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_var_data");
			b.ToTable("var_data", (string?)null);
			b.HasComment("变量信息");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.Curve", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(10)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<string>("Color").IsRequired().HasMaxLength(10)
				.HasColumnType("NVARCHAR2(10)")
				.HasColumnName("color")
				.HasComment("颜色");
			b.Property<DateTime>("CreateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveGroupId").HasColumnType("NUMBER(10)").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("NVARCHAR2(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<int>("Partition").HasColumnType("NUMBER(5)").HasColumnName("partition")
				.HasComment("分区");
			b.Property<int>("SortOrder").HasColumnType("NUMBER(10)").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("NVARCHAR2(50)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.Property<int>("YAxis").HasColumnType("NUMBER(5)").HasColumnName("y_axis")
				.HasComment("Y轴");
			b.HasKey("Id").HasName("pk_curve");
			b.ToTable("curve", (string?)null);
			b.HasComment("曲线");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveAnalysis", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(10)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<string>("Configuration").IsRequired().HasColumnType("text(2000)")
				.HasColumnName("configuration")
				.HasComment("配置");
			b.Property<DateTime>("CreateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveId").HasColumnType("NUMBER(10)").HasColumnName("curve_id")
				.HasComment("曲线ID");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("NVARCHAR2(50)")
				.HasColumnName("name")
				.HasComment("分析名");
			b.Property<int>("SortOrder").HasColumnType("NUMBER(10)").HasColumnName("sort_order")
				.HasComment("排序号");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_analysis");
			b.ToTable("curve_analysis", (string?)null);
			b.HasComment("曲线分析配置");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveBusinessLabel", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(10)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<DateTime>("CreateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveGroupId").HasColumnType("NUMBER(10)").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<bool>("IsAttachAnnotation").HasColumnType("NUMBER(1)").HasColumnName("is_attach_annotation")
				.HasComment("是否附件曲线标注");
			b.Property<bool>("IsHistory").HasColumnType("NUMBER(1)").HasColumnName("is_history")
				.HasComment("是否历史曲线查询");
			b.Property<bool>("IsRealTime").HasColumnType("NUMBER(1)").HasColumnName("is_real_time")
				.HasComment("是否实时曲线绘制");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("NVARCHAR2(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<int>("SortOrder").HasColumnType("NUMBER(10)").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("NVARCHAR2(50)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<int>("Type").HasColumnType("NUMBER(10)").HasColumnName("type")
				.HasComment("业务标签类型");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_business_label");
			b.ToTable("curve_business_label", (string?)null);
			b.HasComment("曲线业务标签");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveGroup", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(10)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<DateTime>("CreateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("NVARCHAR2(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<string>("RealTimeClearSignal").HasMaxLength(50).HasColumnType("NVARCHAR2(50)")
				.HasColumnName("real_time_clear_signal")
				.HasComment("实时清除信号");
			b.Property<int>("RealTimeClearSignalRule").HasMaxLength(10).HasColumnType("NUMBER(10)")
				.HasColumnName("real_time_clear_signal_rule")
				.HasComment("实时清除信号-判断规则");
			b.Property<int>("RealTimeRenderFreq").HasMaxLength(50).HasColumnType("NUMBER(10)")
				.HasColumnName("real_time_render_freq")
				.HasComment("实时绘制频率-值");
			b.Property<string>("RealTimeRenderFreqUnit").IsRequired().HasMaxLength(5)
				.HasColumnType("NVARCHAR2(5)")
				.HasColumnName("real_time_render_freq_unit")
				.HasComment("实时绘制频率-单位");
			b.Property<string>("RealTimeRenderSignal").HasMaxLength(50).HasColumnType("NVARCHAR2(50)")
				.HasColumnName("real_time_render_signal")
				.HasComment("实时绘制信号");
			b.Property<int>("RealTimeRenderSignalRule").HasMaxLength(10).HasColumnType("NUMBER(10)")
				.HasColumnName("real_time_render_signal_rule")
				.HasComment("实时绘制信号-判断规则");
			b.Property<bool>("RealTimeSignalEnabled").HasColumnType("NUMBER(1)").HasColumnName("real_time_signal_enabled")
				.HasComment("启用实时绘制信号/清除信号");
			b.Property<int>("SortOrder").HasColumnType("NUMBER(10)").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_group");
			b.ToTable("curve_group", (string?)null);
			b.HasComment("曲线组");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveGroupTrigger", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("NUMBER(10)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<DateTime>("CreateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveGroupId").HasColumnType("NUMBER(10)").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<DateTime?>("RealTimeRenderSignalLastTriggerTime").HasColumnType("TIMESTAMP(7)").HasColumnName("real_time_render_signal_last_trigger_time")
				.HasComment("实时绘制信号-上一次触发时间");
			b.Property<DateTime>("UpdateTime").HasColumnType("TIMESTAMP(7)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_group_trigger");
			b.ToTable("curve_group_trigger", (string?)null);
			b.HasComment("曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖");
		});
	}
}
