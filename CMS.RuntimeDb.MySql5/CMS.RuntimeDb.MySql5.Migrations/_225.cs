using System;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace CMS.RuntimeDb.MySql5.Migrations;

[DbContext(typeof(RuntimeDbContext))]
[Migration("20241127103555_2.25")]
public class _225 : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AlterDatabase().Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("cms_user_claim_definition", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键", "ascii_general_ci");
			int? maxLength = 191;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(191)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "字段名").Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> type = table.Column<byte>("tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "字段类型");
			maxLength = 65535;
			OperationBuilder<AddColumnOperation> options_value = table.Column<string>("longtext", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "Options类型的选项").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				type = type,
				options_value = options_value,
				tips = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "提示").Annotation("MySql:CharSet", "utf8mb4"),
				sort = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_cms_user_claim_definition", x => x.id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("curve", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			OperationBuilder<AddColumnOperation> curve_group_id = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "曲线组Id");
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 10;
			OperationBuilder<AddColumnOperation> color = table.Column<string>("varchar(10)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "颜色").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 50;
			return new
			{
				id = id,
				curve_group_id = curve_group_id,
				name = name,
				color = color,
				tag_name = table.Column<string>("varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "变量名").Annotation("MySql:CharSet", "utf8mb4"),
				partition = table.Column<ushort>("smallint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "分区"),
				y_axis = table.Column<ushort>("smallint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "Y轴"),
				sort_order = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				create_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
				update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve", x => x.id);
		}, "曲线").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("curve_analysis", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			OperationBuilder<AddColumnOperation> curve_id = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "曲线ID");
			int? maxLength = 50;
			return new
			{
				id = id,
				curve_id = curve_id,
				name = table.Column<string>("varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "分析名").Annotation("MySql:CharSet", "utf8mb4"),
				configuration = table.Column<string>("text", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "配置").Annotation("MySql:CharSet", "utf8mb4"),
				sort_order = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序号"),
				create_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
				update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_analysis", x => x.id);
		}, "曲线分析配置").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("curve_business_label", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			OperationBuilder<AddColumnOperation> curve_group_id = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "曲线组Id");
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 50;
			return new
			{
				id = id,
				curve_group_id = curve_group_id,
				name = name,
				tag_name = table.Column<string>("varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "变量名").Annotation("MySql:CharSet", "utf8mb4"),
				type = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "业务标签类型"),
				is_real_time = table.Column<bool>("tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否实时曲线绘制"),
				is_history = table.Column<bool>("tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否历史曲线查询"),
				is_attach_annotation = table.Column<bool>("tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否附件曲线标注"),
				sort_order = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				create_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
				update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_business_label", x => x.id);
		}, "曲线业务标签").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("curve_group", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> sort_order = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序");
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_render_freq = table.Column<int>("int", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "实时绘制频率-值");
			maxLength = 5;
			OperationBuilder<AddColumnOperation> real_time_render_freq_unit = table.Column<string>("varchar(5)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "实时绘制频率-单位").Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> real_time_signal_enabled = table.Column<bool>("tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "启用实时绘制信号/清除信号");
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_render_signal = table.Column<string>("varchar(50)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, null, "实时绘制信号").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 10;
			OperationBuilder<AddColumnOperation> real_time_render_signal_rule = table.Column<int>("int", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "实时绘制信号-判断规则");
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_clear_signal = table.Column<string>("varchar(50)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, null, "实时清除信号").Annotation("MySql:CharSet", "utf8mb4");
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
				real_time_clear_signal = real_time_clear_signal,
				real_time_clear_signal_rule = table.Column<int>("int", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "实时清除信号-判断规则"),
				create_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
				update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_group", x => x.id);
		}, "曲线组").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("curve_group_trigger", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
			curve_group_id = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "曲线组Id"),
			real_time_render_signal_last_trigger_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "实时绘制信号-上一次触发时间"),
			create_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
			update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_group_trigger", x => x.id);
		}, "曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("device_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> device = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "操作设备").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			OperationBuilder<AddColumnOperation> operationBuilder = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "变量组").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			OperationBuilder<AddColumnOperation> tag_name = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "变量名").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			OperationBuilder<AddColumnOperation> tag_description = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "变量描述").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 65535;
			OperationBuilder<AddColumnOperation> dynamic_params = table.Column<string>("longtext", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "可变参数，例如变量名").Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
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
				@operator = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, "operator", nullable: false, null, null, null, null, "操作者").Annotation("MySql:CharSet", "utf8mb4"),
				type = table.Column<byte>("tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "操作类型")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_device_log", x => x.id);
		}, "设备日志").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("formula", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "Id").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			OperationBuilder<AddColumnOperation> formula_set_id = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "配方集Id").Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> dynamic_fields = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "配方动态字段").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				formula_set_id = formula_set_id,
				dynamic_fields = dynamic_fields,
				updater_id = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "更新人id").Annotation("MySql:CharSet", "utf8mb4"),
				update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_formula", x => x.id);
		}, "运行时配方实体").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("formula_apply_record", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "Id").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
			formula_id = table.Column<long>("bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "配方id"),
			formula_name = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "配方名称").Annotation("MySql:CharSet", "utf8mb4")
		}, null, table =>
		{
			table.PrimaryKey("pk_formula_apply_record", x => x.id);
		}, "配方应用记录").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("login_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
			int? maxLength = 255;
			return new
			{
				id = id,
				record_time = record_time,
				@operator = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, "operator", nullable: false, null, null, null, null, "操作者").Annotation("MySql:CharSet", "utf8mb4"),
				type = table.Column<byte>("tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "操作类型")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_login_log", x => x.id);
		}, "登录日志").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("module_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> module_key = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "模块名的key").Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> target = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "操作对象").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 65535;
			OperationBuilder<AddColumnOperation> dynamic_params = table.Column<string>("longtext", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "可变参数").Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("datetime(0)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
			maxLength = 255;
			return new
			{
				id = id,
				module_key = module_key,
				target = target,
				dynamic_params = dynamic_params,
				record_time = record_time,
				@operator = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, "operator", nullable: false, null, null, null, null, "操作者").Annotation("MySql:CharSet", "utf8mb4"),
				type = table.Column<byte>("tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "操作类型")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_module_log", x => x.id);
		}, "模块日志").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("organization", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键", "ascii_general_ci");
			int? maxLength = 191;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(191)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "名称").Annotation("MySql:CharSet", "utf8mb4");
			OperationBuilder<AddColumnOperation> parent_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "上级部门id", "ascii_general_ci");
			OperationBuilder<AddColumnOperation> role_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "关联的角色id", "ascii_general_ci");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				parent_id = parent_id,
				role_id = role_id,
				description = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "描述").Annotation("MySql:CharSet", "utf8mb4"),
				sort = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_organization", x => x.id);
		}, "组织架构").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("password_history", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键", "ascii_general_ci"),
			user_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "用户ID", "ascii_general_ci"),
			password_hash = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "密码哈希").Annotation("MySql:CharSet", "utf8mb4"),
			update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新时间")
		}, null, table =>
		{
			table.PrimaryKey("pk_password_history", x => x.id);
		}, "密码历史记录").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("role_claims", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			int? maxLength = 191;
			return new
			{
				id = id,
				claim_type = table.Column<string>("varchar(191)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "权限类型").Annotation("MySql:CharSet", "utf8mb4"),
				claim_value = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "权限值").Annotation("MySql:CharSet", "utf8mb4"),
				type = table.Column<byte>("tinyint unsigned", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "授权类型"),
				role_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, null, "ascii_general_ci")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_role_claims", x => x.id);
		}, "角色权限").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("roles", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键", "ascii_general_ci");
			int? maxLength = 191;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("varchar(191)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "角色名").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				remark = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "备注").Annotation("MySql:CharSet", "utf8mb4"),
				sort = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新时间"),
				concurrency_stamp = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "乐观锁").Annotation("MySql:CharSet", "utf8mb4"),
				normalized_name = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "角色名字").Annotation("MySql:CharSet", "utf8mb4")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_roles", x => x.id);
		}, "角色").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("user_claims", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
			int? maxLength = 191;
			return new
			{
				id = id,
				claim_type = table.Column<string>("varchar(191)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "权限类型").Annotation("MySql:CharSet", "utf8mb4"),
				claim_value = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "权限值").Annotation("MySql:CharSet", "utf8mb4"),
				user_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "对应的用户id", "ascii_general_ci")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_user_claims", x => x.id);
		}, "用户字段值").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("user_logins", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "用户id", "ascii_general_ci"),
			provider_key = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "提供者的键").Annotation("MySql:CharSet", "utf8mb4"),
			provider_display_name = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "登录提供者显示名字").Annotation("MySql:CharSet", "utf8mb4"),
			login_provider = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "登录提供者").Annotation("MySql:CharSet", "utf8mb4")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_logins", x => x.user_id);
		}).Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("user_roles", (ColumnsBuilder table) => new
		{
			role_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "角色id", "ascii_general_ci"),
			user_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "用户id", "ascii_general_ci")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
		}, "用户角色，一个用户有多个角色").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("user_tokens", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "用户id", "ascii_general_ci"),
			login_provider = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "登录提供者").Annotation("MySql:CharSet", "utf8mb4"),
			name = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "token名字").Annotation("MySql:CharSet", "utf8mb4"),
			value = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "token值").Annotation("MySql:CharSet", "utf8mb4")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_tokens", x => x.user_id);
		}, "用户token表").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("users", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键", "ascii_general_ci");
			int? maxLength = 191;
			OperationBuilder<AddColumnOperation> user_name = table.Column<string>("varchar(191)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "用户名").Annotation("MySql:CharSet", "utf8mb4");
			maxLength = 255;
			return new
			{
				id = id,
				user_name = user_name,
				name = table.Column<string>("varchar(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "姓名").Annotation("MySql:CharSet", "utf8mb4"),
				organization_id = table.Column<Guid>("char(36)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "组织架构Id，一个用户只关联一个", "ascii_general_ci"),
				sort = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新时间"),
				password_update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "密码更新时间，用于处理密码过期，创建用户或者修改密码时更新"),
				has_update_password = table.Column<bool>("tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否已经更新密码，用于处理首次登录强制修改密码"),
				locked = table.Column<bool>("tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否锁定"),
				lock_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "锁定时间"),
				access_failed_count = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "登录失败次数"),
				concurrency_stamp = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "并发乐观锁").Annotation("MySql:CharSet", "utf8mb4"),
				email = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "邮件").Annotation("MySql:CharSet", "utf8mb4"),
				email_confirmed = table.Column<bool>("tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "邮件确认"),
				two_factor_enabled = table.Column<bool>("tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "双因素工厂是否启用"),
				security_stamp = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "乐观锁").Annotation("MySql:CharSet", "utf8mb4"),
				phone_number_confirmed = table.Column<bool>("tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "手机是否已确认"),
				phone_number = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "手机号").Annotation("MySql:CharSet", "utf8mb4"),
				password_hash = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "密码的hash").Annotation("MySql:CharSet", "utf8mb4"),
				normalized_user_name = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "用户名").Annotation("MySql:CharSet", "utf8mb4"),
				normalized_email = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "邮箱地址").Annotation("MySql:CharSet", "utf8mb4"),
				lockout_end = table.Column<DateTimeOffset>("datetime(6)", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "锁住用户什么时候截至"),
				lockout_enabled = table.Column<bool>("tinyint(1)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否锁定用户")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_users", x => x.id);
		}, "用户信息").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.CreateTable("var_data", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("int", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
			exit_value = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "退出值").Annotation("MySql:CharSet", "utf8mb4"),
			exit_client_value = table.Column<string>("longtext", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "客户端退出值").Annotation("MySql:CharSet", "utf8mb4"),
			create_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
			update_time = table.Column<DateTime>("datetime(6)", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
		}, null, table =>
		{
			table.PrimaryKey("pk_var_data", x => x.id);
		}, "变量信息").Annotation("MySql:CharSet", "utf8mb4");
		migrationBuilder.InsertData("roles", new string[7] { "id", "concurrency_stamp", "name", "normalized_name", "remark", "sort", "update_time" }, new object[7]
		{
			new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
			"ce8b34ba-32f2-4c31-a529-de9a30ca3a31",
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
		migrationBuilder.DropTable("curve_analysis");
		migrationBuilder.DropTable("curve_business_label");
		migrationBuilder.DropTable("curve_group");
		migrationBuilder.DropTable("curve_group_trigger");
		migrationBuilder.DropTable("device_log");
		migrationBuilder.DropTable("formula");
		migrationBuilder.DropTable("formula_apply_record");
		migrationBuilder.DropTable("login_log");
		migrationBuilder.DropTable("module_log");
		migrationBuilder.DropTable("organization");
		migrationBuilder.DropTable("password_history");
		migrationBuilder.DropTable("role_claims");
		migrationBuilder.DropTable("roles");
		migrationBuilder.DropTable("user_claims");
		migrationBuilder.DropTable("user_logins");
		migrationBuilder.DropTable("user_roles");
		migrationBuilder.DropTable("user_tokens");
		migrationBuilder.DropTable("users");
		migrationBuilder.DropTable("var_data");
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
			b.Property<string>("Name").IsRequired().HasMaxLength(191)
				.HasColumnType("varchar(191)")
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
				ConcurrencyStamp = "ce8b34ba-32f2-4c31-a529-de9a30ca3a31",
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
			b.Property<string>("ClaimType").IsRequired().HasMaxLength(191)
				.HasColumnType("varchar(191)")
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
			b.Property<bool>("HasUpdatePassword").HasColumnType("tinyint(1)").HasColumnName("has_update_password")
				.HasComment("是否已经更新密码，用于处理首次登录强制修改密码");
			b.Property<DateTime?>("LockTime").HasColumnType("datetime(6)").HasColumnName("lock_time")
				.HasComment("锁定时间");
			b.Property<bool>("Locked").HasColumnType("tinyint(1)").HasColumnName("locked")
				.HasComment("是否锁定");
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
			b.Property<DateTime?>("PasswordUpdateTime").HasColumnType("datetime(6)").HasColumnName("password_update_time")
				.HasComment("密码更新时间，用于处理密码过期，创建用户或者修改密码时更新");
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
			b.Property<string>("UserName").IsRequired().HasMaxLength(191)
				.HasColumnType("varchar(191)")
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
			b.Property<string>("ClaimType").IsRequired().HasMaxLength(191)
				.HasColumnType("varchar(191)")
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
			b.Property<string>("Name").IsRequired().HasMaxLength(191)
				.HasColumnType("varchar(191)")
				.HasColumnName("name")
				.HasComment("字段名");
			b.Property<string>("OptionsValue").IsRequired().HasMaxLength(65535)
				.HasColumnType("longtext")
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
			b.Property<string>("DynamicParams").IsRequired().HasMaxLength(65535)
				.HasColumnType("longtext")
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
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.Formulas.RuntimeFormula", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint")
				.HasColumnName("id")
				.HasComment("Id");
			b.Property<string>("DynamicFields").IsRequired().HasColumnType("longtext")
				.HasColumnName("dynamic_fields")
				.HasComment("配方动态字段");
			b.Property<string>("FormulaSetId").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("formula_set_id")
				.HasComment("配方集Id");
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新时间");
			b.Property<string>("UpdaterId").IsRequired().HasMaxLength(255)
				.HasColumnType("varchar(255)")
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
			b.Property<long>("FormulaId").HasColumnType("bigint").HasColumnName("formula_id")
				.HasComment("配方id");
			b.Property<string>("FormulaName").IsRequired().HasColumnType("longtext")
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
			b.Property<string>("DynamicParams").IsRequired().HasMaxLength(65535)
				.HasColumnType("longtext")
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
			b.Property<string>("Name").IsRequired().HasMaxLength(191)
				.HasColumnType("varchar(191)")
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
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.PasswordHistory", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("char(36)")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("PasswordHash").IsRequired().HasColumnType("longtext")
				.HasColumnName("password_hash")
				.HasComment("密码哈希");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新时间");
			b.Property<Guid>("UserId").HasColumnType("char(36)").HasColumnName("user_id")
				.HasComment("用户ID");
			b.HasKey("Id").HasName("pk_password_history");
			b.ToTable("password_history", (string?)null);
			b.HasComment("密码历史记录");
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
		modelBuilder.Entity("CMS.Unit.Trend.Models.CurveAnalysis", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("Configuration").IsRequired().HasColumnType("text")
				.HasColumnName("configuration")
				.HasComment("配置");
			b.Property<DateTime>("CreateTime").HasColumnType("datetime(6)").HasColumnName("create_time")
				.HasComment("创建数据时间");
			b.Property<int>("CurveId").HasColumnType("int").HasColumnName("curve_id")
				.HasComment("曲线ID");
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("varchar(50)")
				.HasColumnName("name")
				.HasComment("分析名");
			b.Property<int>("SortOrder").HasColumnType("int").HasColumnName("sort_order")
				.HasComment("排序号");
			b.Property<DateTime>("UpdateTime").HasColumnType("datetime(6)").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.HasKey("Id").HasName("pk_curve_analysis");
			b.ToTable("curve_analysis", (string?)null);
			b.HasComment("曲线分析配置");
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
