using System;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.RuntimeDb.SqlServer.Migrations;

[DbContext(typeof(RuntimeDbContext))]
[Migration("20231113053202_AddComment")]
public class AddComment : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AlterTable("var_data", null, "变量信息");
		migrationBuilder.AlterTable("user_roles", null, "用户角色，一个用户有多个角色");
		migrationBuilder.AlterTable("user_claims", null, "用户字段值");
		migrationBuilder.AlterTable("roles", null, "角色");
		migrationBuilder.AlterTable("role_claims", null, "角色权限");
		migrationBuilder.AlterTable("organization", null, "组织架构");
		migrationBuilder.AlterTable("module_log", null, "模块日志");
		migrationBuilder.AlterTable("login_log", null, "登录日志");
		migrationBuilder.AlterTable("device_log", null, "设备日志");
		migrationBuilder.AlterTable("curve_group_trigger", null, "曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖");
		migrationBuilder.AlterTable("curve_group", null, "曲线组");
		migrationBuilder.AlterTable("curve_business_label", null, "曲线业务标签");
		migrationBuilder.AlterTable("curve", null, "曲线");
		Type typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("user_name", "users", "nvarchar(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "用户名");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "users", "datetime2", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime2", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "users", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("organization_id", "users", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "组织架构Id，一个用户只关联一个");
		int? maxLength = 255;
		typeFromHandle = typeof(string);
		int? oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "users", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "姓名");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "roles", "datetime2", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime2", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "roles", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("remark", "roles", "nvarchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "备注");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("name", "roles", "nvarchar(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "角色名");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "roles", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "organization", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("role_id", "organization", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "关联的角色id");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("parent_id", "organization", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "上级部门id");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "organization", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("description", "organization", "nvarchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "描述");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "organization", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("target", "module_log", "nvarchar(max)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(max)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作对象");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("module_key", "module_log", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "模块名的key");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "module_log", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "可变参数");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_name", "device_log", "nvarchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量名");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_description", "device_log", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量描述");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("group", "device_log", "nvarchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量组");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "device_log", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "可变参数，例如变量名");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("device", "device_log", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "操作设备");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("real_time_render_signal_last_trigger_time", "curve_group_trigger", "datetime2", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "datetime2", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "实时绘制信号-上一次触发时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve_group_trigger", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "曲线组Id");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve_group", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("real_time_signal_enabled", "curve_group", "bit", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bit", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "启用实时绘制信号/清除信号");
		oldMaxLength = 10;
		typeFromHandle = typeof(int);
		maxLength = 10;
		migrationBuilder.AlterColumn<int>("real_time_render_signal_rule", "curve_group", "int", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "实时绘制信号-判断规则");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("real_time_render_signal", "curve_group", "nvarchar(50)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "nvarchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "实时绘制信号");
		oldMaxLength = 5;
		typeFromHandle = typeof(string);
		maxLength = 5;
		migrationBuilder.AlterColumn<string>("real_time_render_freq_unit", "curve_group", "nvarchar(5)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(5)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "实时绘制频率-单位");
		maxLength = 50;
		typeFromHandle = typeof(int);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<int>("real_time_render_freq", "curve_group", "int", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "实时绘制频率-值");
		oldMaxLength = 10;
		typeFromHandle = typeof(int);
		maxLength = 10;
		migrationBuilder.AlterColumn<int>("real_time_clear_signal_rule", "curve_group", "int", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "实时清除信号-判断规则");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("real_time_clear_signal", "curve_group", "nvarchar(50)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "nvarchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, "实时清除信号");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve_group", "nvarchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("type", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "业务标签类型");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("tag_name", "curve_business_label", "nvarchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量名");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve_business_label", "nvarchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_real_time", "curve_business_label", "bit", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bit", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "是否实时曲线绘制");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_history", "curve_business_label", "bit", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bit", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "是否历史曲线查询");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_attach_annotation", "curve_business_label", "bit", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bit", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "是否附件曲线标注");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "曲线组Id");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("y_axis", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "Y轴");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("tag_name", "curve", "nvarchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "变量名");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("partition", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "分区");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve", "nvarchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "名称");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "曲线组Id");
		maxLength = 10;
		typeFromHandle = typeof(string);
		oldMaxLength = 10;
		migrationBuilder.AlterColumn<string>("color", "curve", "nvarchar(10)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(10)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "颜色");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "cms_user_claim_definition", "tinyint", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "字段类型");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("tips", "cms_user_claim_definition", "nvarchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "提示");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "cms_user_claim_definition", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "排序");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("options_value", "cms_user_claim_definition", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "Options类型的选项");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "cms_user_claim_definition", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "字段名");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "cms_user_claim_definition", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, "主键");
		migrationBuilder.UpdateData("roles", "id", new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"), "concurrency_stamp", "3ca0b352-172d-43d8-9b89-00fddc99e2cb");
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AlterTable("var_data", null, null, "变量信息");
		migrationBuilder.AlterTable("user_roles", null, null, "用户角色，一个用户有多个角色");
		migrationBuilder.AlterTable("user_claims", null, null, "用户字段值");
		migrationBuilder.AlterTable("roles", null, null, "角色");
		migrationBuilder.AlterTable("role_claims", null, null, "角色权限");
		migrationBuilder.AlterTable("organization", null, null, "组织架构");
		migrationBuilder.AlterTable("module_log", null, null, "模块日志");
		migrationBuilder.AlterTable("login_log", null, null, "登录日志");
		migrationBuilder.AlterTable("device_log", null, null, "设备日志");
		migrationBuilder.AlterTable("curve_group_trigger", null, null, "曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖");
		migrationBuilder.AlterTable("curve_group", null, null, "曲线组");
		migrationBuilder.AlterTable("curve_business_label", null, null, "曲线业务标签");
		migrationBuilder.AlterTable("curve", null, null, "曲线");
		Type typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("user_name", "users", "nvarchar(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "用户名");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "users", "datetime2", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime2", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "users", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("organization_id", "users", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "组织架构Id，一个用户只关联一个");
		int? maxLength = 255;
		typeFromHandle = typeof(string);
		int? oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "users", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "姓名");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("update_time", "roles", "datetime2", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "datetime2", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "更新时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "roles", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("remark", "roles", "nvarchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "备注");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("name", "roles", "nvarchar(450)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(450)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "角色名");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "roles", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "organization", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("role_id", "organization", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "关联的角色id");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("parent_id", "organization", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "上级部门id");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "organization", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "名称");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("description", "organization", "nvarchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "描述");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "organization", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("target", "module_log", "nvarchar(max)", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(max)", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作对象");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("module_key", "module_log", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "模块名的key");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "module_log", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "可变参数");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_name", "device_log", "nvarchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量名");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("tag_description", "device_log", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量描述");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("group", "device_log", "nvarchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量组");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("dynamic_params", "device_log", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "可变参数，例如变量名");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("device", "device_log", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "操作设备");
		typeFromHandle = typeof(DateTime);
		migrationBuilder.AlterColumn<DateTime>("real_time_render_signal_last_trigger_time", "curve_group_trigger", "datetime2", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "datetime2", null, null, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "实时绘制信号-上一次触发时间");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve_group_trigger", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "曲线组Id");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve_group", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("real_time_signal_enabled", "curve_group", "bit", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bit", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "启用实时绘制信号/清除信号");
		oldMaxLength = 10;
		typeFromHandle = typeof(int);
		maxLength = 10;
		migrationBuilder.AlterColumn<int>("real_time_render_signal_rule", "curve_group", "int", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "实时绘制信号-判断规则");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("real_time_render_signal", "curve_group", "nvarchar(50)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "nvarchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "实时绘制信号");
		oldMaxLength = 5;
		typeFromHandle = typeof(string);
		maxLength = 5;
		migrationBuilder.AlterColumn<string>("real_time_render_freq_unit", "curve_group", "nvarchar(5)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(5)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "实时绘制频率-单位");
		maxLength = 50;
		typeFromHandle = typeof(int);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<int>("real_time_render_freq", "curve_group", "int", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "实时绘制频率-值");
		oldMaxLength = 10;
		typeFromHandle = typeof(int);
		maxLength = 10;
		migrationBuilder.AlterColumn<int>("real_time_clear_signal_rule", "curve_group", "int", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "实时清除信号-判断规则");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("real_time_clear_signal", "curve_group", "nvarchar(50)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "nvarchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: true, null, null, null, null, null, null, "实时清除信号");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve_group", "nvarchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "名称");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("type", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "业务标签类型");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("tag_name", "curve_business_label", "nvarchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量名");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve_business_label", "nvarchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "名称");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_real_time", "curve_business_label", "bit", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bit", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "是否实时曲线绘制");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_history", "curve_business_label", "bit", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bit", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "是否历史曲线查询");
		typeFromHandle = typeof(bool);
		migrationBuilder.AlterColumn<bool>("is_attach_annotation", "curve_business_label", "bit", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "bit", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "是否附件曲线标注");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve_business_label", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "曲线组Id");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("y_axis", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "Y轴");
		maxLength = 50;
		typeFromHandle = typeof(string);
		oldMaxLength = 50;
		migrationBuilder.AlterColumn<string>("tag_name", "curve", "nvarchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(50)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "变量名");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort_order", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("partition", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "分区");
		oldMaxLength = 50;
		typeFromHandle = typeof(string);
		maxLength = 50;
		migrationBuilder.AlterColumn<string>("name", "curve", "nvarchar(50)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(50)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "名称");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("curve_group_id", "curve", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "曲线组Id");
		maxLength = 10;
		typeFromHandle = typeof(string);
		oldMaxLength = 10;
		migrationBuilder.AlterColumn<string>("color", "curve", "nvarchar(10)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(10)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "颜色");
		typeFromHandle = typeof(byte);
		migrationBuilder.AlterColumn<byte>("type", "cms_user_claim_definition", "tinyint", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "tinyint", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "字段类型");
		oldMaxLength = 255;
		typeFromHandle = typeof(string);
		maxLength = 255;
		migrationBuilder.AlterColumn<string>("tips", "cms_user_claim_definition", "nvarchar(255)", null, oldMaxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, maxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "提示");
		typeFromHandle = typeof(int);
		migrationBuilder.AlterColumn<int>("sort", "cms_user_claim_definition", "int", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "int", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "排序");
		typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("options_value", "cms_user_claim_definition", "json", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "json", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "Options类型的选项");
		maxLength = 255;
		typeFromHandle = typeof(string);
		oldMaxLength = 255;
		migrationBuilder.AlterColumn<string>("name", "cms_user_claim_definition", "nvarchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "nvarchar(255)", null, oldMaxLength, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "字段名");
		typeFromHandle = typeof(Guid);
		migrationBuilder.AlterColumn<Guid>("id", "cms_user_claim_definition", "uniqueidentifier", null, null, rowVersion: false, null, nullable: false, null, null, null, typeFromHandle, "uniqueidentifier", null, null, oldRowVersion: false, oldNullable: false, null, null, null, null, null, null, "主键");
		migrationBuilder.UpdateData("roles", "id", new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"), "concurrency_stamp", "face0820-71f1-4bf3-aba5-bc57f20e298f");
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "6.0.16").HasAnnotation("Relational:MaxIdentifierLength", 128);
		modelBuilder.UseIdentityColumns(1L);
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("ConcurrencyStamp").HasColumnType("nvarchar(max)").HasColumnName("concurrency_stamp");
			b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(450)")
				.HasColumnName("name")
				.HasComment("角色名");
			b.Property<string>("NormalizedName").HasColumnType("nvarchar(max)").HasColumnName("normalized_name");
			b.Property<string>("Remark").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("remark")
				.HasComment("备注");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time")
				.HasComment("更新时间");
			b.HasKey("Id").HasName("pk_roles");
			b.HasIndex("Name").IsUnique().HasDatabaseName("ix_roles_name");
			b.ToTable("roles", (string?)null);
			b.HasComment("角色");
			b.HasData(new
			{
				Id = new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
				ConcurrencyStamp = "3ca0b352-172d-43d8-9b89-00fddc99e2cb",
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
			b.HasComment("角色权限");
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
				.HasColumnName("name")
				.HasComment("姓名");
			b.Property<string>("NormalizedEmail").HasColumnType("nvarchar(max)").HasColumnName("normalized_email");
			b.Property<string>("NormalizedUserName").HasColumnType("nvarchar(max)").HasColumnName("normalized_user_name");
			b.Property<Guid>("OrganizationId").HasColumnType("uniqueidentifier").HasColumnName("organization_id")
				.HasComment("组织架构Id，一个用户只关联一个");
			b.Property<string>("PasswordHash").HasColumnType("nvarchar(max)").HasColumnName("password_hash");
			b.Property<string>("PhoneNumber").HasColumnType("nvarchar(max)").HasColumnName("phone_number");
			b.Property<bool>("PhoneNumberConfirmed").HasColumnType("bit").HasColumnName("phone_number_confirmed");
			b.Property<string>("SecurityStamp").HasColumnType("nvarchar(max)").HasColumnName("security_stamp");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort")
				.HasComment("排序");
			b.Property<bool>("TwoFactorEnabled").HasColumnType("bit").HasColumnName("two_factor_enabled");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time")
				.HasComment("更新时间");
			b.Property<string>("UserName").IsRequired().HasColumnType("nvarchar(450)")
				.HasColumnName("user_name")
				.HasComment("用户名");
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
			b.HasComment("用户字段值");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSUserClaimDefinition", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("name")
				.HasComment("字段名");
			b.Property<string>("OptionsValue").IsRequired().HasColumnType("json")
				.HasColumnName("options_value")
				.HasComment("Options类型的选项");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort")
				.HasComment("排序");
			b.Property<string>("Tips").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("tips")
				.HasComment("提示");
			b.Property<byte>("Type").HasColumnType("tinyint").HasColumnName("type")
				.HasComment("字段类型");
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
			b.HasComment("用户角色，一个用户有多个角色");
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
				.HasColumnName("device")
				.HasComment("操作设备");
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json")
				.HasColumnName("dynamic_params")
				.HasComment("可变参数，例如变量名");
			b.Property<string>("Group").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("group")
				.HasComment("变量组");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("operator");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time");
			b.Property<string>("TagDescription").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("tag_description")
				.HasComment("变量描述");
			b.Property<string>("TagName").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<byte>("Type").HasColumnType("tinyint").HasColumnName("type");
			b.HasKey("Id").HasName("pk_device_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_device_log_record_time");
			b.ToTable("device_log", (string?)null);
			b.HasComment("设备日志");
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
			b.HasComment("登录日志");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.ModuleLog", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id");
			b.Property<long>("Id").UseIdentityColumn(1L);
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json")
				.HasColumnName("dynamic_params")
				.HasComment("可变参数");
			b.Property<string>("ModuleKey").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("module_key")
				.HasComment("模块名的key");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("operator");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time");
			b.Property<string>("Target").IsRequired().HasColumnType("nvarchar(max)")
				.HasColumnName("target")
				.HasComment("操作对象");
			b.Property<byte>("Type").HasColumnType("tinyint").HasColumnName("type");
			b.HasKey("Id").HasName("pk_module_log");
			b.HasIndex("RecordTime").HasDatabaseName("ix_module_log_record_time");
			b.ToTable("module_log", (string?)null);
			b.HasComment("模块日志");
		});
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.Organization", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("Description").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("description")
				.HasComment("描述");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("nvarchar(255)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<Guid>("ParentId").HasColumnType("uniqueidentifier").HasColumnName("parent_id")
				.HasComment("上级部门id");
			b.Property<Guid>("RoleId").HasColumnType("uniqueidentifier").HasColumnName("role_id")
				.HasComment("关联的角色id");
			b.Property<int>("Sort").HasColumnType("int").HasColumnName("sort")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_organization");
			b.HasIndex("Name", "ParentId").IsUnique().HasDatabaseName("ix_organization_name_parent_id");
			b.ToTable("organization", (string?)null);
			b.HasComment("组织架构");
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
			b.HasComment("变量信息");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.Curve", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<string>("Color").IsRequired().HasMaxLength(10)
				.HasColumnType("nvarchar(10)")
				.HasColumnName("color")
				.HasComment("颜色");
			b.Property<DateTime>("CreateTime").HasColumnType("datetime2").HasColumnName("create_time");
			b.Property<int>("CurveGroupId").HasColumnType("int").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("nvarchar(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<int>("Partition").HasColumnType("int").HasColumnName("partition")
				.HasComment("分区");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("nvarchar(50)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.Property<int>("YAxis").HasColumnType("int").HasColumnName("y_axis")
				.HasComment("Y轴");
			b.HasKey("Id").HasName("pk_curve");
			b.ToTable("curve", (string?)null);
			b.HasComment("曲线");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveBusinessLabel", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<DateTime>("CreateTime").HasColumnType("datetime2").HasColumnName("create_time");
			b.Property<int>("CurveGroupId").HasColumnType("int").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<bool>("IsAttachAnnotation").HasColumnType("bit").HasColumnName("is_attach_annotation")
				.HasComment("是否附件曲线标注");
			b.Property<bool>("IsHistory").HasColumnType("bit").HasColumnName("is_history")
				.HasComment("是否历史曲线查询");
			b.Property<bool>("IsRealTime").HasColumnType("bit").HasColumnName("is_real_time")
				.HasComment("是否实时曲线绘制");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("nvarchar(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("nvarchar(50)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<int>("Type").HasColumnType("int").HasColumnName("type")
				.HasComment("业务标签类型");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_curve_business_label");
			b.ToTable("curve_business_label", (string?)null);
			b.HasComment("曲线业务标签");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveGroup", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<DateTime>("CreateTime").HasColumnType("datetime2").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("nvarchar(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<string>("RealTimeClearSignal").HasMaxLength(50).HasColumnType("nvarchar(50)")
				.HasColumnName("real_time_clear_signal")
				.HasComment("实时清除信号");
			b.Property<int>("RealTimeClearSignalRule").HasMaxLength(10).HasColumnType("int")
				.HasColumnName("real_time_clear_signal_rule")
				.HasComment("实时清除信号-判断规则");
			b.Property<int>("RealTimeRenderFreq").HasMaxLength(50).HasColumnType("int")
				.HasColumnName("real_time_render_freq")
				.HasComment("实时绘制频率-值");
			b.Property<string>("RealTimeRenderFreqUnit").IsRequired().HasMaxLength(5)
				.HasColumnType("nvarchar(5)")
				.HasColumnName("real_time_render_freq_unit")
				.HasComment("实时绘制频率-单位");
			b.Property<string>("RealTimeRenderSignal").HasMaxLength(50).HasColumnType("nvarchar(50)")
				.HasColumnName("real_time_render_signal")
				.HasComment("实时绘制信号");
			b.Property<int>("RealTimeRenderSignalRule").HasMaxLength(10).HasColumnType("int")
				.HasColumnName("real_time_render_signal_rule")
				.HasComment("实时绘制信号-判断规则");
			b.Property<bool>("RealTimeSignalEnabled").HasColumnType("bit").HasColumnName("real_time_signal_enabled")
				.HasComment("启用实时绘制信号/清除信号");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_curve_group");
			b.ToTable("curve_group", (string?)null);
			b.HasComment("曲线组");
		});
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveGroupTrigger", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id");
			b.Property<int>("Id").UseIdentityColumn(1L);
			b.Property<DateTime>("CreateTime").HasColumnType("datetime2").HasColumnName("create_time");
			b.Property<int>("CurveGroupId").HasColumnType("int").HasColumnName("curve_group_id")
				.HasComment("曲线组Id");
			b.Property<DateTime?>("RealTimeRenderSignalLastTriggerTime").HasColumnType("datetime2").HasColumnName("real_time_render_signal_last_trigger_time")
				.HasComment("实时绘制信号-上一次触发时间");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime2").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_curve_group_trigger");
			b.ToTable("curve_group_trigger", (string?)null);
			b.HasComment("曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖");
		});
	}
}
