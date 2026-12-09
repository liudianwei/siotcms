using System;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

namespace CMS.RuntimeDb.Postgres.Migrations;

[DbContext(typeof(RuntimeDbContext))]
[Migration("20240529035948_Initialize")]
public class Initialize : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("cms_user_claim_definition", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "字段名");
			OperationBuilder<AddColumnOperation> type = table.Column<byte>("smallint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "字段类型");
			OperationBuilder<AddColumnOperation> options_value = table.Column<string>("json", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "Options类型的选项");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				type = type,
				options_value = options_value,
				tips = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "提示"),
				sort = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				update_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_cms_user_claim_definition", x => x.id);
		});
		migrationBuilder.CreateTable("curve", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
			OperationBuilder<AddColumnOperation> curve_group_id = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "曲线组Id");
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("character varying(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "名称");
			maxLength = 10;
			OperationBuilder<AddColumnOperation> color = table.Column<string>("character varying(10)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "颜色");
			maxLength = 50;
			return new
			{
				id = id,
				curve_group_id = curve_group_id,
				name = name,
				color = color,
				tag_name = table.Column<string>("character varying(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "变量名"),
				partition = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "分区"),
				y_axis = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "Y轴"),
				sort_order = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				create_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
				update_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve", x => x.id);
		}, "曲线");
		migrationBuilder.CreateTable("curve_business_label", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
			OperationBuilder<AddColumnOperation> curve_group_id = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "曲线组Id");
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("character varying(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "名称");
			maxLength = 50;
			return new
			{
				id = id,
				curve_group_id = curve_group_id,
				name = name,
				tag_name = table.Column<string>("character varying(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "变量名"),
				type = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "业务标签类型"),
				is_real_time = table.Column<bool>("boolean", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否实时曲线绘制"),
				is_history = table.Column<bool>("boolean", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否历史曲线查询"),
				is_attach_annotation = table.Column<bool>("boolean", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否附件曲线标注"),
				sort_order = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				create_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
				update_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_business_label", x => x.id);
		}, "曲线业务标签");
		migrationBuilder.CreateTable("curve_group", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
			int? maxLength = 50;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("character varying(50)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "名称");
			OperationBuilder<AddColumnOperation> sort_order = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序");
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_render_freq = table.Column<int>("integer", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "实时绘制频率-值");
			maxLength = 5;
			OperationBuilder<AddColumnOperation> real_time_render_freq_unit = table.Column<string>("character varying(5)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "实时绘制频率-单位");
			OperationBuilder<AddColumnOperation> real_time_signal_enabled = table.Column<bool>("boolean", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "启用实时绘制信号/清除信号");
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_render_signal = table.Column<string>("character varying(50)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, null, "实时绘制信号");
			maxLength = 10;
			OperationBuilder<AddColumnOperation> real_time_render_signal_rule = table.Column<int>("integer", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "实时绘制信号-判断规则");
			maxLength = 50;
			OperationBuilder<AddColumnOperation> real_time_clear_signal = table.Column<string>("character varying(50)", null, maxLength, rowVersion: false, null, nullable: true, null, null, null, null, "实时清除信号");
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
				real_time_clear_signal_rule = table.Column<int>("integer", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "实时清除信号-判断规则"),
				create_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
				update_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_group", x => x.id);
		}, "曲线组");
		migrationBuilder.CreateTable("curve_group_trigger", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
			curve_group_id = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "曲线组Id"),
			real_time_render_signal_last_trigger_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "实时绘制信号-上一次触发时间"),
			create_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
			update_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
		}, null, table =>
		{
			table.PrimaryKey("pk_curve_group_trigger", x => x.id);
		}, "曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖");
		migrationBuilder.CreateTable("device_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> device = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "操作设备");
			maxLength = 255;
			OperationBuilder<AddColumnOperation> operationBuilder = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "变量组");
			maxLength = 255;
			OperationBuilder<AddColumnOperation> tag_name = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "变量名");
			maxLength = 255;
			OperationBuilder<AddColumnOperation> tag_description = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "变量描述");
			OperationBuilder<AddColumnOperation> dynamic_params = table.Column<string>("json", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "可变参数，例如变量名");
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("timestamp", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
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
				@operator = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, "operator", nullable: false, null, null, null, null, "操作者"),
				type = table.Column<byte>("smallint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "操作类型")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_device_log", x => x.id);
		}, "设备日志");
		migrationBuilder.CreateTable("formula", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "Id").Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "名称");
			maxLength = 255;
			OperationBuilder<AddColumnOperation> formula_set_id = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "配方集Id");
			OperationBuilder<AddColumnOperation> dynamic_fields = table.Column<string>("json", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "配方动态字段");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				formula_set_id = formula_set_id,
				dynamic_fields = dynamic_fields,
				updater_id = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "更新人id"),
				update_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_formula", x => x.id);
		}, "运行时配方实体");
		migrationBuilder.CreateTable("login_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("timestamp", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
			int? maxLength = 255;
			return new
			{
				id = id,
				record_time = record_time,
				@operator = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, "operator", nullable: false, null, null, null, null, "操作者"),
				type = table.Column<byte>("smallint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "操作类型")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_login_log", x => x.id);
		}, "登录日志");
		migrationBuilder.CreateTable("module_log", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<long>("bigint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> module_key = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "模块名的key");
			OperationBuilder<AddColumnOperation> target = table.Column<string>("text", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "操作对象");
			OperationBuilder<AddColumnOperation> dynamic_params = table.Column<string>("json", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "可变参数");
			OperationBuilder<AddColumnOperation> record_time = table.Column<DateTime>("timestamp", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "记录时间，设为0是因为精度只需要到秒即可");
			maxLength = 255;
			return new
			{
				id = id,
				module_key = module_key,
				target = target,
				dynamic_params = dynamic_params,
				record_time = record_time,
				@operator = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, "operator", nullable: false, null, null, null, null, "操作者"),
				type = table.Column<byte>("smallint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "操作类型")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_module_log", x => x.id);
		}, "模块日志");
		migrationBuilder.CreateTable("organization", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键");
			int? maxLength = 255;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "名称");
			OperationBuilder<AddColumnOperation> parent_id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "上级部门id");
			OperationBuilder<AddColumnOperation> role_id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "关联的角色id");
			maxLength = 255;
			return new
			{
				id = id,
				name = name,
				parent_id = parent_id,
				role_id = role_id,
				description = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "描述"),
				sort = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				update_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新时间")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_organization", x => x.id);
		}, "组织架构");
		migrationBuilder.CreateTable("role_claims", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("integer").Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
			claim_type = table.Column<string>("text", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "权限类型"),
			claim_value = table.Column<string>("text", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "权限值"),
			type = table.Column<byte>("smallint", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "授权类型"),
			role_id = table.Column<Guid>("uuid")
		}, null, table =>
		{
			table.PrimaryKey("pk_role_claims", x => x.id);
		}, "角色权限");
		migrationBuilder.CreateTable("roles", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键");
			OperationBuilder<AddColumnOperation> name = table.Column<string>("text", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "角色名");
			int? maxLength = 255;
			return new
			{
				id = id,
				name = name,
				remark = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "备注"),
				sort = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				update_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新时间"),
				concurrency_stamp = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "乐观锁"),
				normalized_name = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "角色名字")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_roles", x => x.id);
		}, "角色");
		migrationBuilder.CreateTable("user_claims", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
			claim_type = table.Column<string>("text", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "权限类型"),
			claim_value = table.Column<string>("text", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "权限值"),
			user_id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "对应的用户id")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_claims", x => x.id);
		}, "用户字段值");
		migrationBuilder.CreateTable("user_logins", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "用户id"),
			provider_key = table.Column<string>("text", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "提供者的键"),
			provider_display_name = table.Column<string>("text", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "登录提供者显示名字"),
			login_provider = table.Column<string>("text", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "登录提供者")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_logins", x => x.user_id);
		});
		migrationBuilder.CreateTable("user_roles", (ColumnsBuilder table) => new
		{
			role_id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "角色id"),
			user_id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "用户id")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
		}, "用户角色，一个用户有多个角色");
		migrationBuilder.CreateTable("user_tokens", (ColumnsBuilder table) => new
		{
			user_id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "用户id"),
			login_provider = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "登录提供者"),
			name = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "token名字"),
			value = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "token值")
		}, null, table =>
		{
			table.PrimaryKey("pk_user_tokens", x => x.user_id);
		}, "用户token表");
		migrationBuilder.CreateTable("users", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键");
			OperationBuilder<AddColumnOperation> user_name = table.Column<string>("text", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "用户名");
			int? maxLength = 255;
			return new
			{
				id = id,
				user_name = user_name,
				name = table.Column<string>("character varying(255)", null, maxLength, rowVersion: false, null, nullable: false, null, null, null, null, "姓名"),
				organization_id = table.Column<Guid>("uuid", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "组织架构Id，一个用户只关联一个"),
				sort = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "排序"),
				update_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新时间"),
				access_failed_count = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "登录失败次数"),
				concurrency_stamp = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "并发乐观锁"),
				email = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "邮件"),
				email_confirmed = table.Column<bool>("boolean", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "邮件确认"),
				two_factor_enabled = table.Column<bool>("boolean", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "双因素工厂是否启用"),
				security_stamp = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "乐观锁"),
				phone_number_confirmed = table.Column<bool>("boolean", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "手机是否已确认"),
				phone_number = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "手机号"),
				password_hash = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "密码的hash"),
				normalized_user_name = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "用户名"),
				normalized_email = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "邮箱地址"),
				lockout_end = table.Column<DateTimeOffset>("timestamp with time zone", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "锁住用户什么时候截至"),
				lockout_enabled = table.Column<bool>("boolean", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "是否锁定用户")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_users", x => x.id);
		}, "用户信息");
		migrationBuilder.CreateTable("var_data", (ColumnsBuilder table) => new
		{
			id = table.Column<int>("integer", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "主键").Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
			exit_value = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "退出值"),
			exit_client_value = table.Column<string>("text", null, null, rowVersion: false, null, nullable: true, null, null, null, null, "客户端退出值"),
			create_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "创建数据时间"),
			update_time = table.Column<DateTime>("timestamp with time zone", null, null, rowVersion: false, null, nullable: false, null, null, null, null, "更新数据时间")
		}, null, table =>
		{
			table.PrimaryKey("pk_var_data", x => x.id);
		}, "变量信息");
		migrationBuilder.InsertData("roles", new string[7] { "id", "concurrency_stamp", "name", "normalized_name", "remark", "sort", "update_time" }, new object[7]
		{
			new Guid("1a52780a-c7ac-436c-8ede-aec80f8e6631"),
			"1b4b9407-15a6-439e-805e-6a4251b6d38a",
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
		migrationBuilder.DropTable("curve_group_trigger");
		migrationBuilder.DropTable("device_log");
		migrationBuilder.DropTable("formula");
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
		migrationBuilder.DropTable("var_data");
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "6.0.16").HasAnnotation("Relational:MaxIdentifierLength", 63);
		modelBuilder.UseIdentityByDefaultColumns();
		modelBuilder.Entity("CMS.RuntimeDb.Models.Entities.CMSRole", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid")
				.HasColumnName("id")
				.HasComment("主键");
			b.Property<string>("ConcurrencyStamp").HasColumnType("text").HasColumnName("concurrency_stamp")
				.HasComment("乐观锁");
			b.Property<string>("Name").IsRequired().HasColumnType("text")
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
				ConcurrencyStamp = "1b4b9407-15a6-439e-805e-6a4251b6d38a",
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
			b.Property<string>("ClaimType").IsRequired().HasColumnType("text")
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
			b.Property<string>("ConcurrencyStamp").HasColumnType("text").HasColumnName("concurrency_stamp")
				.HasComment("并发乐观锁");
			b.Property<string>("Email").HasColumnType("text").HasColumnName("email")
				.HasComment("邮件");
			b.Property<bool>("EmailConfirmed").HasColumnType("boolean").HasColumnName("email_confirmed")
				.HasComment("邮件确认");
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
			b.Property<string>("UserName").IsRequired().HasColumnType("text")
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
			b.Property<string>("ClaimType").IsRequired().HasColumnType("text")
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
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("name")
				.HasComment("字段名");
			b.Property<string>("OptionsValue").IsRequired().HasColumnType("json")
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
			b.Property<string>("Device").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("device")
				.HasComment("操作设备");
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json")
				.HasColumnName("dynamic_params")
				.HasComment("可变参数，例如变量名");
			b.Property<string>("Group").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("group")
				.HasComment("变量组");
			b.Property<string>("Operator").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
				.HasColumnName("operator")
				.HasComment("操作者");
			b.Property<DateTime>("RecordTime").HasColumnType("datetime(0)").HasColumnName("record_time")
				.HasComment("记录时间，设为0是因为精度只需要到秒即可");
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
			b.Property<string>("DynamicFields").IsRequired().HasColumnType("json")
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
			b.Property<string>("DynamicParams").IsRequired().HasColumnType("json")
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
			b.Property<string>("Name").IsRequired().HasMaxLength(255)
				.HasColumnType("character varying(255)")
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
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("character varying(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<int>("Partition").HasColumnType("integer").HasColumnName("partition")
				.HasComment("分区");
			b.Property<int>("SortOrder").HasColumnType("integer").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("character varying(50)")
				.HasColumnName("tag_name")
				.HasComment("变量名");
			b.Property<DateTime>("UpdateTime").HasColumnType("timestamp with time zone").HasColumnName("update_time")
				.HasComment("更新数据时间");
			b.Property<int>("YAxis").HasColumnType("integer").HasColumnName("y_axis")
				.HasComment("Y轴");
			b.HasKey("Id").HasName("pk_curve");
			b.ToTable("curve", (string?)null);
			b.HasComment("曲线");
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
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("character varying(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<int>("SortOrder").HasColumnType("integer").HasColumnName("sort_order")
				.HasComment("排序");
			b.Property<string>("TagName").IsRequired().HasMaxLength(50)
				.HasColumnType("character varying(50)")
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
			b.Property<string>("Name").IsRequired().HasMaxLength(50)
				.HasColumnType("character varying(50)")
				.HasColumnName("name")
				.HasComment("名称");
			b.Property<string>("RealTimeClearSignal").HasMaxLength(50).HasColumnType("character varying(50)")
				.HasColumnName("real_time_clear_signal")
				.HasComment("实时清除信号");
			b.Property<int>("RealTimeClearSignalRule").HasMaxLength(10).HasColumnType("integer")
				.HasColumnName("real_time_clear_signal_rule")
				.HasComment("实时清除信号-判断规则");
			b.Property<int>("RealTimeRenderFreq").HasMaxLength(50).HasColumnType("integer")
				.HasColumnName("real_time_render_freq")
				.HasComment("实时绘制频率-值");
			b.Property<string>("RealTimeRenderFreqUnit").IsRequired().HasMaxLength(5)
				.HasColumnType("character varying(5)")
				.HasColumnName("real_time_render_freq_unit")
				.HasComment("实时绘制频率-单位");
			b.Property<string>("RealTimeRenderSignal").HasMaxLength(50).HasColumnType("character varying(50)")
				.HasColumnName("real_time_render_signal")
				.HasComment("实时绘制信号");
			b.Property<int>("RealTimeRenderSignalRule").HasMaxLength(10).HasColumnType("integer")
				.HasColumnName("real_time_render_signal_rule")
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
