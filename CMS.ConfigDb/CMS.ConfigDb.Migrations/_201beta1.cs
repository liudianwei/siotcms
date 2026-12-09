using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace CMS.ConfigDb.Migrations;

[DbContext(typeof(ConfigDbContext))]
[Migration("20221219142245_2.0.1-beta.1")]
public class _201beta1 : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("view_image_groups");
		migrationBuilder.DropTable("view_images");
		object defaultValue = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified);
		migrationBuilder.AddColumn<DateTime>("create_time", "view_nodes", "TEXT", null, null, rowVersion: false, null, nullable: false, defaultValue);
		defaultValue = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified);
		migrationBuilder.AddColumn<DateTime>("create_time", "view_infos", "TEXT", null, null, rowVersion: false, null, nullable: false, defaultValue);
		defaultValue = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified);
		migrationBuilder.AddColumn<DateTime>("create_time", "var_io_tags", "TEXT", null, null, rowVersion: false, null, nullable: false, defaultValue);
		defaultValue = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified);
		migrationBuilder.AddColumn<DateTime>("create_time", "var_io_groups", "TEXT", null, null, rowVersion: false, null, nullable: false, defaultValue);
		defaultValue = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified);
		migrationBuilder.AddColumn<DateTime>("create_time", "var_io_devices", "TEXT", null, null, rowVersion: false, null, nullable: false, defaultValue);
		defaultValue = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified);
		migrationBuilder.AddColumn<DateTime>("create_time", "var_inner_tags", "TEXT", null, null, rowVersion: false, null, nullable: false, defaultValue);
		defaultValue = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified);
		migrationBuilder.AddColumn<DateTime>("create_time", "var_inner_groups", "TEXT", null, null, rowVersion: false, null, nullable: false, defaultValue);
		migrationBuilder.AddColumn<string>("cache_config_clear_cache", "filing_tables", "TEXT", null, null, rowVersion: false, null, nullable: false, "");
		migrationBuilder.AddColumn<bool>("cache_config_enable_cache", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, false);
		migrationBuilder.AddColumn<int>("cache_config_quantity_limit", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("cache_config_time_span_limit", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("cache_config_time_span_limit_unit", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_backup_exceed", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_backup_exceed_unit", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_backup_frequency", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_backup_frequency_unit", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<string>("storage_config_backup_path", "filing_tables", "TEXT", null, null, rowVersion: false, null, nullable: false, "");
		migrationBuilder.AddColumn<DateTime>("storage_config_backup_trigger_time", "filing_tables", "TEXT", null, null, rowVersion: false, null, nullable: true);
		migrationBuilder.AddColumn<int>("storage_config_clear_frequency", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_clear_frequency_unit", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_clear_retain", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_clear_retain_unit", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<DateTime>("storage_config_clear_trigger_time", "filing_tables", "TEXT", null, null, rowVersion: false, null, nullable: true);
		migrationBuilder.AddColumn<bool>("storage_config_scheduled_backup", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, false);
		migrationBuilder.AddColumn<bool>("storage_config_scheduled_clear", "filing_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, false);
		Type typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("condition", "filing_table_triggers", "TEXT", null, null, rowVersion: false, null, nullable: true, null, null, null, typeFromHandle, "TEXT");
		migrationBuilder.AddColumn<string>("alarm_point_ids", "filing_table_triggers", "TEXT", null, null, rowVersion: false, null, nullable: true);
		migrationBuilder.AddColumn<int>("storage_config_backup_exceed", "aggregate_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_backup_exceed_unit", "aggregate_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_backup_frequency", "aggregate_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_backup_frequency_unit", "aggregate_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<string>("storage_config_backup_path", "aggregate_tables", "TEXT", null, null, rowVersion: false, null, nullable: false, "");
		migrationBuilder.AddColumn<DateTime>("storage_config_backup_trigger_time", "aggregate_tables", "TEXT", null, null, rowVersion: false, null, nullable: true);
		migrationBuilder.AddColumn<int>("storage_config_clear_frequency", "aggregate_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_clear_frequency_unit", "aggregate_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_clear_retain", "aggregate_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<int>("storage_config_clear_retain_unit", "aggregate_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<DateTime>("storage_config_clear_trigger_time", "aggregate_tables", "TEXT", null, null, rowVersion: false, null, nullable: true);
		migrationBuilder.AddColumn<bool>("storage_config_scheduled_backup", "aggregate_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, false);
		migrationBuilder.AddColumn<bool>("storage_config_scheduled_clear", "aggregate_tables", "INTEGER", null, null, rowVersion: false, null, nullable: false, false);
		migrationBuilder.CreateTable("aggregate_table_triggers", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			aggregate_table_id = table.Column<Guid>("TEXT"),
			trigger_type = table.Column<int>("INTEGER"),
			effective_date_time = table.Column<DateTime>("TEXT"),
			frequency_value = table.Column<int>("INTEGER"),
			frequency_unit = table.Column<int>("INTEGER"),
			match_all = table.Column<bool>("INTEGER"),
			condition = table.Column<string>("TEXT"),
			condition_detail = table.Column<int>("INTEGER"),
			frequency_check = table.Column<bool>("INTEGER")
		}, null, table =>
		{
			table.PrimaryKey("pk_aggregate_table_triggers", x => x.id);
		});
		migrationBuilder.CreateTable("alarm_folders", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			name = table.Column<string>("TEXT"),
			parent_id = table.Column<Guid>("TEXT", null, null, rowVersion: false, null, nullable: true),
			sort = table.Column<int>("INTEGER"),
			create_time = table.Column<DateTime>("TEXT"),
			update_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_alarm_folders", x => x.id);
		});
		migrationBuilder.CreateTable("alarm_groups", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			folder_id = table.Column<Guid>("TEXT", null, null, rowVersion: false, null, nullable: true),
			name = table.Column<string>("TEXT"),
			sort = table.Column<int>("INTEGER"),
			create_time = table.Column<DateTime>("TEXT"),
			update_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_alarm_groups", x => x.id);
		});
		migrationBuilder.CreateTable("alarm_levels", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			name = table.Column<string>("TEXT"),
			create_time = table.Column<DateTime>("TEXT"),
			update_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_alarm_levels", x => x.id);
		});
		migrationBuilder.CreateTable("alarm_type_groups", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			name = table.Column<string>("TEXT"),
			sort = table.Column<int>("INTEGER"),
			create_time = table.Column<DateTime>("TEXT"),
			update_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_alarm_type_groups", x => x.id);
		});
		migrationBuilder.CreateTable("event_stores", (ColumnsBuilder table) => new
		{
			key = table.Column<string>("TEXT"),
			value = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true)
		}, null, table =>
		{
			table.PrimaryKey("pk_event_stores", x => x.key);
		});
		migrationBuilder.CreateTable("groups", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			name = table.Column<string>("TEXT"),
			parent_id = table.Column<long>("INTEGER"),
			level = table.Column<int>("INTEGER"),
			sort = table.Column<int>("INTEGER"),
			create_date_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_groups", x => x.id);
		});
		migrationBuilder.CreateTable("language_lists", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			language_type = table.Column<string>("TEXT"),
			name = table.Column<string>("TEXT"),
			enable = table.Column<bool>("INTEGER"),
			create_date_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_language_lists", x => x.id);
		});
		migrationBuilder.CreateTable("originals", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			text = table.Column<string>("TEXT"),
			automatic = table.Column<bool>("INTEGER"),
			create_date_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_originals", x => x.id);
		});
		migrationBuilder.CreateTable("pages", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			group_id = table.Column<long>("INTEGER"),
			name = table.Column<string>("TEXT"),
			sort = table.Column<int>("INTEGER")
		}, null, table =>
		{
			table.PrimaryKey("pk_pages", x => x.id);
		});
		migrationBuilder.CreateTable("translations", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			original_id = table.Column<long>("INTEGER"),
			language_list_id = table.Column<long>("INTEGER"),
			text = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			create_date_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_translations", x => x.id);
		});
		migrationBuilder.CreateTable("view_mappings", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			original_id = table.Column<long>("INTEGER"),
			mapping_type = table.Column<int>("INTEGER"),
			project_id = table.Column<string>("TEXT"),
			attachment_id = table.Column<string>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_view_mappings", x => x.id);
		});
		migrationBuilder.CreateTable("view_settings", (ColumnsBuilder table) => new
		{
			key = table.Column<string>("TEXT"),
			value = table.Column<string>("TEXT"),
			create_time = table.Column<DateTime>("TEXT"),
			update_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_view_settings", x => x.key);
		});
		migrationBuilder.CreateTable("alarm_points", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			group_id = table.Column<Guid>("TEXT"),
			name = table.Column<string>("TEXT"),
			content = table.Column<string>("TEXT"),
			expression = table.Column<string>("TEXT"),
			level_id = table.Column<Guid>("TEXT"),
			alarm_group_id = table.Column<Guid>("TEXT", null, null, rowVersion: false, null, nullable: true),
			alarm_level_id = table.Column<Guid>("TEXT", null, null, rowVersion: false, null, nullable: true),
			create_time = table.Column<DateTime>("TEXT"),
			update_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_alarm_points", x => x.id);
			table.ForeignKey("fk_alarm_points_alarm_groups_alarm_group_id", x => x.alarm_group_id, "alarm_groups", "id");
			table.ForeignKey("fk_alarm_points_alarm_levels_alarm_level_id", x => x.alarm_level_id, "alarm_levels", "id");
		});
		migrationBuilder.CreateTable("alarm_point_alarm_types", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			alarm_point_id = table.Column<Guid>("TEXT"),
			alarm_type_id = table.Column<Guid>("TEXT"),
			create_time = table.Column<DateTime>("TEXT"),
			update_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_alarm_point_alarm_types", x => x.id);
			table.ForeignKey("fk_alarm_point_alarm_types_alarm_points_alarm_point_id", x => x.alarm_point_id, "alarm_points", "id", null, ReferentialAction.NoAction, ReferentialAction.Cascade);
		});
		migrationBuilder.CreateTable("alarm_record_configs", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			fid = table.Column<Guid>("TEXT"),
			type = table.Column<int>("INTEGER"),
			alarm_point_id = table.Column<Guid>("TEXT", null, null, rowVersion: false, null, nullable: true),
			is_check = table.Column<bool>("INTEGER"),
			create_time = table.Column<DateTime>("TEXT"),
			update_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_alarm_record_configs", x => x.id);
			table.ForeignKey("fk_alarm_record_configs_alarm_points_alarm_point_id", x => x.alarm_point_id, "alarm_points", "id");
		});
		migrationBuilder.CreateTable("alarm_types", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			group_id = table.Column<Guid>("TEXT"),
			name = table.Column<string>("TEXT"),
			alarm_type_group_id = table.Column<Guid>("TEXT", null, null, rowVersion: false, null, nullable: true),
			alarm_point_id = table.Column<Guid>("TEXT", null, null, rowVersion: false, null, nullable: true),
			create_time = table.Column<DateTime>("TEXT"),
			update_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_alarm_types", x => x.id);
			table.ForeignKey("fk_alarm_types_alarm_points_alarm_point_id", x => x.alarm_point_id, "alarm_points", "id");
			table.ForeignKey("fk_alarm_types_alarm_type_groups_alarm_type_group_id", x => x.alarm_type_group_id, "alarm_type_groups", "id");
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"104d20d18aec41cc9bb21066579f2e85",
			"",
			"报警点ID",
			2,
			new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
			"",
			1
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"1fbcd14cf372416d8a637f65e7815042",
			"",
			"报警级别",
			2,
			new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
			"",
			7
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"208c49d7d62a4a42b22e68960bfd3c7c",
			"",
			"报警名称",
			2,
			new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
			"",
			6
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"27de6c1c038a4f16b09e9a009873eb17",
			"",
			"报警点ID",
			2,
			new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
			"",
			1
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"3e1d35a7e78349699c2ef57938f71934",
			"",
			"报警级别",
			2,
			new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
			"",
			8
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"638fc52f83d14f0f8076b223fa626cb5",
			"",
			"报警名称",
			2,
			new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
			"",
			5
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"76e62fce15174e60b8e06a9a79652a9b",
			"",
			"恢复时间",
			3,
			new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
			"",
			3
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"8251c39bc1934b6b96e7fd82f315ba62",
			"",
			"报警信息",
			2,
			new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
			"",
			6
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"966236b2a2da48a18a3a96d5e5d55dab",
			"",
			"报警时间",
			3,
			new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
			"",
			2
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"9973cc1222f9437c8647ed66efe76179",
			"",
			"报警时间",
			3,
			new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
			"",
			2
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"c669da55102f497fb9e1609099bf3c0d",
			"",
			"报警组",
			2,
			new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
			"",
			5
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"d574d458ff66474aa9b8502fa22810f1",
			"",
			"报警信息",
			2,
			new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
			"",
			7
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"d9b0aa5b7ca5487b973e50711ccb4d21",
			"",
			"报警组",
			2,
			new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
			"",
			4
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"e06e7965beab42d9af0e1ba49ef27ab2",
			"",
			"状态",
			2,
			new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
			"",
			3
		});
		migrationBuilder.InsertData("filing_table_fields", new string[7] { "id", "associated_variable", "field_name", "field_type", "filing_table_id", "formula", "sort" }, new object[7]
		{
			"e98c74ea7e69423e88ee83c33e19c1b9",
			"",
			"状态",
			2,
			new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
			"",
			4
		});
		migrationBuilder.InsertData("filing_tables", new string[23]
		{
			"id", "cache_config_clear_cache", "cache_config_enable_cache", "cache_config_quantity_limit", "cache_config_time_span_limit", "cache_config_time_span_limit_unit", "create_date_time", "folder_id", "name", "sort",
			"storage_config_backup_exceed", "storage_config_backup_exceed_unit", "storage_config_backup_frequency", "storage_config_backup_frequency_unit", "storage_config_backup_path", "storage_config_backup_trigger_time", "storage_config_clear_frequency", "storage_config_clear_frequency_unit", "storage_config_clear_retain", "storage_config_clear_retain_unit",
			"storage_config_clear_trigger_time", "storage_config_scheduled_backup", "storage_config_scheduled_clear"
		}, new object[23]
		{
			new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
			"",
			false,
			0,
			0,
			0,
			new DateTime(2022, 12, 19, 22, 22, 45, 478, DateTimeKind.Local).AddTicks(2666L),
			new Guid("f620b182-7169-4563-98af-9d076c186163"),
			"报警管理-实时表",
			1,
			0,
			0,
			0,
			0,
			"",
			null,
			0,
			0,
			0,
			0,
			null,
			false,
			false
		});
		migrationBuilder.InsertData("filing_tables", new string[23]
		{
			"id", "cache_config_clear_cache", "cache_config_enable_cache", "cache_config_quantity_limit", "cache_config_time_span_limit", "cache_config_time_span_limit_unit", "create_date_time", "folder_id", "name", "sort",
			"storage_config_backup_exceed", "storage_config_backup_exceed_unit", "storage_config_backup_frequency", "storage_config_backup_frequency_unit", "storage_config_backup_path", "storage_config_backup_trigger_time", "storage_config_clear_frequency", "storage_config_clear_frequency_unit", "storage_config_clear_retain", "storage_config_clear_retain_unit",
			"storage_config_clear_trigger_time", "storage_config_scheduled_backup", "storage_config_scheduled_clear"
		}, new object[23]
		{
			new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
			"",
			false,
			0,
			0,
			0,
			new DateTime(2022, 12, 19, 22, 22, 45, 478, DateTimeKind.Local).AddTicks(2667L),
			new Guid("f620b182-7169-4563-98af-9d076c186163"),
			"报警管理-历史表",
			2,
			0,
			0,
			0,
			0,
			"",
			null,
			0,
			0,
			0,
			0,
			null,
			false,
			false
		});
		migrationBuilder.InsertData("folders", new string[6] { "id", "create_date_time", "level", "name", "parent_id", "sort" }, new object[6]
		{
			new Guid("f620b182-7169-4563-98af-9d076c186163"),
			new DateTime(2022, 12, 19, 22, 22, 45, 478, DateTimeKind.Local).AddTicks(2575L),
			0,
			"报警管理",
			new Guid("00000000-0000-0000-0000-000000000000"),
			1
		});
		migrationBuilder.CreateIndex("ix_alarm_point_alarm_types_alarm_point_id", "alarm_point_alarm_types", "alarm_point_id");
		migrationBuilder.CreateIndex("ix_alarm_points_alarm_group_id", "alarm_points", "alarm_group_id");
		migrationBuilder.CreateIndex("ix_alarm_points_alarm_level_id", "alarm_points", "alarm_level_id");
		migrationBuilder.CreateIndex("ix_alarm_record_configs_alarm_point_id", "alarm_record_configs", "alarm_point_id");
		migrationBuilder.CreateIndex("ix_alarm_types_alarm_point_id", "alarm_types", "alarm_point_id");
		migrationBuilder.CreateIndex("ix_alarm_types_alarm_type_group_id", "alarm_types", "alarm_type_group_id");
		migrationBuilder.CreateIndex("ix_language_lists_language_type", "language_lists", "language_type", null, unique: true);
		migrationBuilder.CreateIndex("ix_translations_original_id_language_list_id", "translations", new string[2] { "original_id", "language_list_id" }, null, unique: true);
		migrationBuilder.CreateIndex("ix_view_mappings_original_id", "view_mappings", "original_id");
		migrationBuilder.CreateIndex("ix_view_mappings_original_id_project_id_attachment_id_mapping_type", "view_mappings", new string[4] { "original_id", "project_id", "attachment_id", "mapping_type" }, null, unique: true);
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("aggregate_table_triggers");
		migrationBuilder.DropTable("alarm_folders");
		migrationBuilder.DropTable("alarm_point_alarm_types");
		migrationBuilder.DropTable("alarm_record_configs");
		migrationBuilder.DropTable("alarm_types");
		migrationBuilder.DropTable("event_stores");
		migrationBuilder.DropTable("groups");
		migrationBuilder.DropTable("language_lists");
		migrationBuilder.DropTable("originals");
		migrationBuilder.DropTable("pages");
		migrationBuilder.DropTable("translations");
		migrationBuilder.DropTable("view_mappings");
		migrationBuilder.DropTable("view_settings");
		migrationBuilder.DropTable("alarm_points");
		migrationBuilder.DropTable("alarm_type_groups");
		migrationBuilder.DropTable("alarm_groups");
		migrationBuilder.DropTable("alarm_levels");
		migrationBuilder.DeleteData("filing_table_fields", "id", "104d20d18aec41cc9bb21066579f2e85");
		migrationBuilder.DeleteData("filing_table_fields", "id", "1fbcd14cf372416d8a637f65e7815042");
		migrationBuilder.DeleteData("filing_table_fields", "id", "208c49d7d62a4a42b22e68960bfd3c7c");
		migrationBuilder.DeleteData("filing_table_fields", "id", "27de6c1c038a4f16b09e9a009873eb17");
		migrationBuilder.DeleteData("filing_table_fields", "id", "3e1d35a7e78349699c2ef57938f71934");
		migrationBuilder.DeleteData("filing_table_fields", "id", "638fc52f83d14f0f8076b223fa626cb5");
		migrationBuilder.DeleteData("filing_table_fields", "id", "76e62fce15174e60b8e06a9a79652a9b");
		migrationBuilder.DeleteData("filing_table_fields", "id", "8251c39bc1934b6b96e7fd82f315ba62");
		migrationBuilder.DeleteData("filing_table_fields", "id", "966236b2a2da48a18a3a96d5e5d55dab");
		migrationBuilder.DeleteData("filing_table_fields", "id", "9973cc1222f9437c8647ed66efe76179");
		migrationBuilder.DeleteData("filing_table_fields", "id", "c669da55102f497fb9e1609099bf3c0d");
		migrationBuilder.DeleteData("filing_table_fields", "id", "d574d458ff66474aa9b8502fa22810f1");
		migrationBuilder.DeleteData("filing_table_fields", "id", "d9b0aa5b7ca5487b973e50711ccb4d21");
		migrationBuilder.DeleteData("filing_table_fields", "id", "e06e7965beab42d9af0e1ba49ef27ab2");
		migrationBuilder.DeleteData("filing_table_fields", "id", "e98c74ea7e69423e88ee83c33e19c1b9");
		migrationBuilder.DeleteData("filing_tables", "id", new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"));
		migrationBuilder.DeleteData("filing_tables", "id", new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"));
		migrationBuilder.DeleteData("folders", "id", new Guid("f620b182-7169-4563-98af-9d076c186163"));
		migrationBuilder.DropColumn("create_time", "view_nodes");
		migrationBuilder.DropColumn("create_time", "view_infos");
		migrationBuilder.DropColumn("create_time", "var_io_tags");
		migrationBuilder.DropColumn("create_time", "var_io_groups");
		migrationBuilder.DropColumn("create_time", "var_io_devices");
		migrationBuilder.DropColumn("create_time", "var_inner_tags");
		migrationBuilder.DropColumn("create_time", "var_inner_groups");
		migrationBuilder.DropColumn("cache_config_clear_cache", "filing_tables");
		migrationBuilder.DropColumn("cache_config_enable_cache", "filing_tables");
		migrationBuilder.DropColumn("cache_config_quantity_limit", "filing_tables");
		migrationBuilder.DropColumn("cache_config_time_span_limit", "filing_tables");
		migrationBuilder.DropColumn("cache_config_time_span_limit_unit", "filing_tables");
		migrationBuilder.DropColumn("storage_config_backup_exceed", "filing_tables");
		migrationBuilder.DropColumn("storage_config_backup_exceed_unit", "filing_tables");
		migrationBuilder.DropColumn("storage_config_backup_frequency", "filing_tables");
		migrationBuilder.DropColumn("storage_config_backup_frequency_unit", "filing_tables");
		migrationBuilder.DropColumn("storage_config_backup_path", "filing_tables");
		migrationBuilder.DropColumn("storage_config_backup_trigger_time", "filing_tables");
		migrationBuilder.DropColumn("storage_config_clear_frequency", "filing_tables");
		migrationBuilder.DropColumn("storage_config_clear_frequency_unit", "filing_tables");
		migrationBuilder.DropColumn("storage_config_clear_retain", "filing_tables");
		migrationBuilder.DropColumn("storage_config_clear_retain_unit", "filing_tables");
		migrationBuilder.DropColumn("storage_config_clear_trigger_time", "filing_tables");
		migrationBuilder.DropColumn("storage_config_scheduled_backup", "filing_tables");
		migrationBuilder.DropColumn("storage_config_scheduled_clear", "filing_tables");
		migrationBuilder.DropColumn("alarm_point_ids", "filing_table_triggers");
		migrationBuilder.DropColumn("storage_config_backup_exceed", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_backup_exceed_unit", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_backup_frequency", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_backup_frequency_unit", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_backup_path", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_backup_trigger_time", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_clear_frequency", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_clear_frequency_unit", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_clear_retain", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_clear_retain_unit", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_clear_trigger_time", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_scheduled_backup", "aggregate_tables");
		migrationBuilder.DropColumn("storage_config_scheduled_clear", "aggregate_tables");
		Type typeFromHandle = typeof(string);
		migrationBuilder.AlterColumn<string>("condition", "filing_table_triggers", "TEXT", null, null, rowVersion: false, null, nullable: false, "", null, null, typeFromHandle, "TEXT", null, null, oldRowVersion: false, oldNullable: true);
		migrationBuilder.CreateTable("view_image_groups", (ColumnsBuilder table) =>
		{
			int? maxLength = 256;
			return new
			{
				key = table.Column<string>("TEXT", null, maxLength),
				name = table.Column<string>("TEXT"),
				update_time = table.Column<DateTime>("TEXT")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_view_image_groups", x => x.key);
		});
		migrationBuilder.CreateTable("view_images", (ColumnsBuilder table) =>
		{
			int? maxLength = 256;
			return new
			{
				key = table.Column<string>("TEXT", null, maxLength),
				group = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
				name = table.Column<string>("TEXT"),
				update_time = table.Column<DateTime>("TEXT")
			};
		}, null, table =>
		{
			table.PrimaryKey("pk_view_images", x => x.key);
		});
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "6.0.11");
		modelBuilder.Entity("CMS.Framework.Variable.Entities.VarInnerGroup", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_var_inner_groups");
			b.ToTable("var_inner_groups", (string?)null);
		});
		modelBuilder.Entity("CMS.Framework.Variable.Entities.VarInnerTag", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Description").HasColumnType("TEXT").HasColumnName("description");
			b.Property<Guid>("GroupId").HasColumnType("TEXT").HasColumnName("group_id");
			b.Property<string>("HistoryArchive").HasColumnType("TEXT").HasColumnName("history_archive");
			b.Property<int>("InitType").HasColumnType("INTEGER").HasColumnName("init_type");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<string>("SetValue").HasColumnType("TEXT").HasColumnName("set_value");
			b.Property<int?>("StringLength").HasColumnType("INTEGER").HasColumnName("string_length");
			b.Property<byte>("Type").HasColumnType("INTEGER").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_var_inner_tags");
			b.ToTable("var_inner_tags", (string?)null);
		});
		modelBuilder.Entity("CMS.Framework.Variable.Entities.VarIODevice", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Description").HasColumnType("TEXT").HasColumnName("description");
			b.Property<string>("Model").HasColumnType("TEXT").HasColumnName("model");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<string>("Parameters").IsRequired().HasColumnType("TEXT")
				.HasColumnName("parameters");
			b.Property<string>("ProtocolType").IsRequired().HasColumnType("TEXT")
				.HasColumnName("protocol_type");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<string>("Suppiler").HasColumnType("TEXT").HasColumnName("suppiler");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_var_io_devices");
			b.ToTable("var_io_devices", (string?)null);
		});
		modelBuilder.Entity("CMS.Framework.Variable.Entities.VarIOGroup", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<Guid>("DeviceId").HasColumnType("TEXT").HasColumnName("device_id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_var_io_groups");
			b.ToTable("var_io_groups", (string?)null);
		});
		modelBuilder.Entity("CMS.Framework.Variable.Entities.VarIOTag", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<string>("Address").IsRequired().HasColumnType("TEXT")
				.HasColumnName("address");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Description").HasColumnType("TEXT").HasColumnName("description");
			b.Property<Guid>("DeviceId").HasColumnType("TEXT").HasColumnName("device_id");
			b.Property<int?>("Digit").HasColumnType("INTEGER").HasColumnName("digit");
			b.Property<Guid>("GroupId").HasColumnType("TEXT").HasColumnName("group_id");
			b.Property<string>("HistoryArchive").HasColumnType("TEXT").HasColumnName("history_archive");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Rule").HasColumnType("INTEGER").HasColumnName("rule");
			b.Property<int?>("StringLength").HasColumnType("INTEGER").HasColumnName("string_length");
			b.Property<byte>("Type").HasColumnType("INTEGER").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<double?>("Zoom").HasColumnType("REAL").HasColumnName("zoom");
			b.HasKey("Id").HasName("pk_var_io_tags");
			b.ToTable("var_io_tags", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmFolder", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<Guid?>("ParentId").HasColumnType("TEXT").HasColumnName("parent_id");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_alarm_folders");
			b.ToTable("alarm_folders", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmGroup", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<Guid?>("FolderID").HasColumnType("TEXT").HasColumnName("folder_id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_alarm_groups");
			b.ToTable("alarm_groups", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmLevel", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_alarm_levels");
			b.ToTable("alarm_levels", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmPoint", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<Guid?>("AlarmGroupId").HasColumnType("TEXT").HasColumnName("alarm_group_id");
			b.Property<Guid?>("AlarmLevelId").HasColumnType("TEXT").HasColumnName("alarm_level_id");
			b.Property<string>("Content").IsRequired().HasColumnType("TEXT")
				.HasColumnName("content");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Expression").IsRequired().HasColumnType("TEXT")
				.HasColumnName("expression");
			b.Property<Guid>("GroupID").HasColumnType("TEXT").HasColumnName("group_id");
			b.Property<Guid>("LevelID").HasColumnType("TEXT").HasColumnName("level_id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_alarm_points");
			b.HasIndex("AlarmGroupId").HasDatabaseName("ix_alarm_points_alarm_group_id");
			b.HasIndex("AlarmLevelId").HasDatabaseName("ix_alarm_points_alarm_level_id");
			b.ToTable("alarm_points", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmPoint_AlarmType", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<Guid>("AlarmPointID").HasColumnType("TEXT").HasColumnName("alarm_point_id");
			b.Property<Guid>("AlarmTypeID").HasColumnType("TEXT").HasColumnName("alarm_type_id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_alarm_point_alarm_types");
			b.HasIndex("AlarmPointID").HasDatabaseName("ix_alarm_point_alarm_types_alarm_point_id");
			b.ToTable("alarm_point_alarm_types", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmRecordConfig", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<Guid?>("AlarmPointId").HasColumnType("TEXT").HasColumnName("alarm_point_id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<Guid>("Fid").HasColumnType("TEXT").HasColumnName("fid");
			b.Property<bool>("IsCheck").HasColumnType("INTEGER").HasColumnName("is_check");
			b.Property<int>("Type").HasColumnType("INTEGER").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_alarm_record_configs");
			b.HasIndex("AlarmPointId").HasDatabaseName("ix_alarm_record_configs_alarm_point_id");
			b.ToTable("alarm_record_configs", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmType", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<Guid?>("AlarmPointId").HasColumnType("TEXT").HasColumnName("alarm_point_id");
			b.Property<Guid?>("AlarmTypeGroupId").HasColumnType("TEXT").HasColumnName("alarm_type_group_id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<Guid>("GroupID").HasColumnType("TEXT").HasColumnName("group_id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_alarm_types");
			b.HasIndex("AlarmPointId").HasDatabaseName("ix_alarm_types_alarm_point_id");
			b.HasIndex("AlarmTypeGroupId").HasDatabaseName("ix_alarm_types_alarm_type_group_id");
			b.ToTable("alarm_types", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmTypeGroup", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_alarm_type_groups");
			b.ToTable("alarm_type_groups", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Base.Core.Models.Shift", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Name").HasColumnType("TEXT").HasColumnName("name");
			b.Property<string>("EndTime").IsRequired().HasColumnType("TEXT")
				.HasColumnName("end_time");
			b.Property<string>("StartTime").IsRequired().HasColumnType("TEXT")
				.HasColumnName("start_time");
			b.HasKey("Name").HasName("pk_shifts");
			b.ToTable("shifts", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.AggregateTable", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateDateTime").HasColumnType("TEXT").HasColumnName("create_date_time");
			b.Property<Guid>("FolderId").HasColumnType("TEXT").HasColumnName("folder_id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("PreConditionType").HasColumnType("INTEGER").HasColumnName("pre_condition_type");
			b.Property<Guid>("RelativeTableId").HasColumnType("TEXT").HasColumnName("relative_table_id");
			b.Property<int>("RelativeType").HasColumnType("INTEGER").HasColumnName("relative_type");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<int>("StorageConfig_BackupExceed").HasColumnType("INTEGER").HasColumnName("storage_config_backup_exceed");
			b.Property<int>("StorageConfig_BackupExceedUnit").HasColumnType("INTEGER").HasColumnName("storage_config_backup_exceed_unit");
			b.Property<int>("StorageConfig_BackupFrequency").HasColumnType("INTEGER").HasColumnName("storage_config_backup_frequency");
			b.Property<int>("StorageConfig_BackupFrequencyUnit").HasColumnType("INTEGER").HasColumnName("storage_config_backup_frequency_unit");
			b.Property<string>("StorageConfig_BackupPath").IsRequired().HasColumnType("TEXT")
				.HasColumnName("storage_config_backup_path");
			b.Property<DateTime?>("StorageConfig_BackupTriggerTime").HasColumnType("TEXT").HasColumnName("storage_config_backup_trigger_time");
			b.Property<int>("StorageConfig_ClearFrequency").HasColumnType("INTEGER").HasColumnName("storage_config_clear_frequency");
			b.Property<int>("StorageConfig_ClearFrequencyUnit").HasColumnType("INTEGER").HasColumnName("storage_config_clear_frequency_unit");
			b.Property<int>("StorageConfig_ClearRetain").HasColumnType("INTEGER").HasColumnName("storage_config_clear_retain");
			b.Property<int>("StorageConfig_ClearRetainUnit").HasColumnType("INTEGER").HasColumnName("storage_config_clear_retain_unit");
			b.Property<DateTime?>("StorageConfig_ClearTriggerTime").HasColumnType("TEXT").HasColumnName("storage_config_clear_trigger_time");
			b.Property<bool>("StorageConfig_ScheduledBackup").HasColumnType("INTEGER").HasColumnName("storage_config_scheduled_backup");
			b.Property<bool>("StorageConfig_ScheduledClear").HasColumnType("INTEGER").HasColumnName("storage_config_scheduled_clear");
			b.HasKey("Id").HasName("pk_aggregate_tables");
			b.ToTable("aggregate_tables", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.AggregateTableField", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Id").HasColumnType("TEXT").HasColumnName("id");
			b.Property<Guid>("AggregateTableId").HasColumnType("TEXT").HasColumnName("aggregate_table_id");
			b.Property<string>("FieldName").IsRequired().HasColumnType("TEXT")
				.HasColumnName("field_name");
			b.Property<int>("FieldType").HasColumnType("INTEGER").HasColumnName("field_type");
			b.Property<string>("Formula").IsRequired().HasColumnType("TEXT")
				.HasColumnName("formula");
			b.Property<int>("GroupType").HasColumnType("INTEGER").HasColumnName("group_type");
			b.Property<int>("HandleType").HasColumnType("INTEGER").HasColumnName("handle_type");
			b.Property<string>("RelativeFieldId").IsRequired().HasColumnType("TEXT")
				.HasColumnName("relative_field_id");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.HasKey("Id").HasName("pk_aggregate_table_fields");
			b.ToTable("aggregate_table_fields", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.AggregateTableFilter", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("AggregateTableFieldId").IsRequired().HasColumnType("TEXT")
				.HasColumnName("aggregate_table_field_id");
			b.Property<Guid>("AggregateTableId").HasColumnType("TEXT").HasColumnName("aggregate_table_id");
			b.Property<int>("ConditionType").HasColumnType("INTEGER").HasColumnName("condition_type");
			b.Property<string>("Content").IsRequired().HasColumnType("TEXT")
				.HasColumnName("content");
			b.Property<int>("CustomUnit").HasColumnType("INTEGER").HasColumnName("custom_unit");
			b.Property<int>("CustomValue").HasColumnType("INTEGER").HasColumnName("custom_value");
			b.Property<int>("FieldType").HasColumnType("INTEGER").HasColumnName("field_type");
			b.HasKey("Id").HasName("pk_aggregate_table_filters");
			b.ToTable("aggregate_table_filters", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.AggregateTableTrigger", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<Guid>("AggregateTableId").HasColumnType("TEXT").HasColumnName("aggregate_table_id");
			b.Property<string>("Condition").IsRequired().HasColumnType("TEXT")
				.HasColumnName("condition");
			b.Property<int>("ConditionDetail").HasColumnType("INTEGER").HasColumnName("condition_detail");
			b.Property<DateTime>("EffectiveDateTime").HasColumnType("TEXT").HasColumnName("effective_date_time");
			b.Property<bool>("FrequencyCheck").HasColumnType("INTEGER").HasColumnName("frequency_check");
			b.Property<int>("FrequencyUnit").HasColumnType("INTEGER").HasColumnName("frequency_unit");
			b.Property<int>("FrequencyValue").HasColumnType("INTEGER").HasColumnName("frequency_value");
			b.Property<bool>("MatchAll").HasColumnType("INTEGER").HasColumnName("match_all");
			b.Property<int>("TriggerType").HasColumnType("INTEGER").HasColumnName("trigger_type");
			b.HasKey("Id").HasName("pk_aggregate_table_triggers");
			b.ToTable("aggregate_table_triggers", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.FilingTable", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<string>("CacheConfig_ClearCache").IsRequired().HasColumnType("TEXT")
				.HasColumnName("cache_config_clear_cache");
			b.Property<bool>("CacheConfig_EnableCache").HasColumnType("INTEGER").HasColumnName("cache_config_enable_cache");
			b.Property<int>("CacheConfig_QuantityLimit").HasColumnType("INTEGER").HasColumnName("cache_config_quantity_limit");
			b.Property<int>("CacheConfig_TimeSpanLimit").HasColumnType("INTEGER").HasColumnName("cache_config_time_span_limit");
			b.Property<int>("CacheConfig_TimeSpanLimitUnit").HasColumnType("INTEGER").HasColumnName("cache_config_time_span_limit_unit");
			b.Property<DateTime>("CreateDateTime").HasColumnType("TEXT").HasColumnName("create_date_time");
			b.Property<Guid>("FolderId").HasColumnType("TEXT").HasColumnName("folder_id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<int>("StorageConfig_BackupExceed").HasColumnType("INTEGER").HasColumnName("storage_config_backup_exceed");
			b.Property<int>("StorageConfig_BackupExceedUnit").HasColumnType("INTEGER").HasColumnName("storage_config_backup_exceed_unit");
			b.Property<int>("StorageConfig_BackupFrequency").HasColumnType("INTEGER").HasColumnName("storage_config_backup_frequency");
			b.Property<int>("StorageConfig_BackupFrequencyUnit").HasColumnType("INTEGER").HasColumnName("storage_config_backup_frequency_unit");
			b.Property<string>("StorageConfig_BackupPath").IsRequired().HasColumnType("TEXT")
				.HasColumnName("storage_config_backup_path");
			b.Property<DateTime?>("StorageConfig_BackupTriggerTime").HasColumnType("TEXT").HasColumnName("storage_config_backup_trigger_time");
			b.Property<int>("StorageConfig_ClearFrequency").HasColumnType("INTEGER").HasColumnName("storage_config_clear_frequency");
			b.Property<int>("StorageConfig_ClearFrequencyUnit").HasColumnType("INTEGER").HasColumnName("storage_config_clear_frequency_unit");
			b.Property<int>("StorageConfig_ClearRetain").HasColumnType("INTEGER").HasColumnName("storage_config_clear_retain");
			b.Property<int>("StorageConfig_ClearRetainUnit").HasColumnType("INTEGER").HasColumnName("storage_config_clear_retain_unit");
			b.Property<DateTime?>("StorageConfig_ClearTriggerTime").HasColumnType("TEXT").HasColumnName("storage_config_clear_trigger_time");
			b.Property<bool>("StorageConfig_ScheduledBackup").HasColumnType("INTEGER").HasColumnName("storage_config_scheduled_backup");
			b.Property<bool>("StorageConfig_ScheduledClear").HasColumnType("INTEGER").HasColumnName("storage_config_scheduled_clear");
			b.HasKey("Id").HasName("pk_filing_tables");
			b.ToTable("filing_tables", (string?)null);
			b.HasData(new
			{
				Id = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				CacheConfig_ClearCache = "",
				CacheConfig_EnableCache = false,
				CacheConfig_QuantityLimit = 0,
				CacheConfig_TimeSpanLimit = 0,
				CacheConfig_TimeSpanLimitUnit = 0,
				CreateDateTime = new DateTime(2022, 12, 19, 22, 22, 45, 478, DateTimeKind.Local).AddTicks(2666L),
				FolderId = new Guid("f620b182-7169-4563-98af-9d076c186163"),
				Name = "报警管理-实时表",
				Sort = 1,
				StorageConfig_BackupExceed = 0,
				StorageConfig_BackupExceedUnit = 0,
				StorageConfig_BackupFrequency = 0,
				StorageConfig_BackupFrequencyUnit = 0,
				StorageConfig_BackupPath = "",
				StorageConfig_ClearFrequency = 0,
				StorageConfig_ClearFrequencyUnit = 0,
				StorageConfig_ClearRetain = 0,
				StorageConfig_ClearRetainUnit = 0,
				StorageConfig_ScheduledBackup = false,
				StorageConfig_ScheduledClear = false
			}, new
			{
				Id = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				CacheConfig_ClearCache = "",
				CacheConfig_EnableCache = false,
				CacheConfig_QuantityLimit = 0,
				CacheConfig_TimeSpanLimit = 0,
				CacheConfig_TimeSpanLimitUnit = 0,
				CreateDateTime = new DateTime(2022, 12, 19, 22, 22, 45, 478, DateTimeKind.Local).AddTicks(2667L),
				FolderId = new Guid("f620b182-7169-4563-98af-9d076c186163"),
				Name = "报警管理-历史表",
				Sort = 2,
				StorageConfig_BackupExceed = 0,
				StorageConfig_BackupExceedUnit = 0,
				StorageConfig_BackupFrequency = 0,
				StorageConfig_BackupFrequencyUnit = 0,
				StorageConfig_BackupPath = "",
				StorageConfig_ClearFrequency = 0,
				StorageConfig_ClearFrequencyUnit = 0,
				StorageConfig_ClearRetain = 0,
				StorageConfig_ClearRetainUnit = 0,
				StorageConfig_ScheduledBackup = false,
				StorageConfig_ScheduledClear = false
			});
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.FilingTableField", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Id").HasColumnType("TEXT").HasColumnName("id");
			b.Property<string>("AssociatedVariable").IsRequired().HasColumnType("TEXT")
				.HasColumnName("associated_variable");
			b.Property<string>("FieldName").IsRequired().HasColumnType("TEXT")
				.HasColumnName("field_name");
			b.Property<int>("FieldType").HasColumnType("INTEGER").HasColumnName("field_type");
			b.Property<Guid>("FilingTableId").HasColumnType("TEXT").HasColumnName("filing_table_id");
			b.Property<string>("Formula").IsRequired().HasColumnType("TEXT")
				.HasColumnName("formula");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.HasKey("Id").HasName("pk_filing_table_fields");
			b.ToTable("filing_table_fields", (string?)null);
			b.HasData(new
			{
				Id = "104d20d18aec41cc9bb21066579f2e85",
				AssociatedVariable = "",
				FieldName = "报警点ID",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				Sort = 1
			}, new
			{
				Id = "9973cc1222f9437c8647ed66efe76179",
				AssociatedVariable = "",
				FieldName = "报警时间",
				FieldType = 3,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				Sort = 2
			}, new
			{
				Id = "e06e7965beab42d9af0e1ba49ef27ab2",
				AssociatedVariable = "",
				FieldName = "状态",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				Sort = 3
			}, new
			{
				Id = "d9b0aa5b7ca5487b973e50711ccb4d21",
				AssociatedVariable = "",
				FieldName = "报警组",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				Sort = 4
			}, new
			{
				Id = "638fc52f83d14f0f8076b223fa626cb5",
				AssociatedVariable = "",
				FieldName = "报警名称",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				Sort = 5
			}, new
			{
				Id = "8251c39bc1934b6b96e7fd82f315ba62",
				AssociatedVariable = "",
				FieldName = "报警信息",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				Sort = 6
			}, new
			{
				Id = "1fbcd14cf372416d8a637f65e7815042",
				AssociatedVariable = "",
				FieldName = "报警级别",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				Sort = 7
			}, new
			{
				Id = "27de6c1c038a4f16b09e9a009873eb17",
				AssociatedVariable = "",
				FieldName = "报警点ID",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				Sort = 1
			}, new
			{
				Id = "966236b2a2da48a18a3a96d5e5d55dab",
				AssociatedVariable = "",
				FieldName = "报警时间",
				FieldType = 3,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				Sort = 2
			}, new
			{
				Id = "76e62fce15174e60b8e06a9a79652a9b",
				AssociatedVariable = "",
				FieldName = "恢复时间",
				FieldType = 3,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				Sort = 3
			}, new
			{
				Id = "e98c74ea7e69423e88ee83c33e19c1b9",
				AssociatedVariable = "",
				FieldName = "状态",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				Sort = 4
			}, new
			{
				Id = "c669da55102f497fb9e1609099bf3c0d",
				AssociatedVariable = "",
				FieldName = "报警组",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				Sort = 5
			}, new
			{
				Id = "208c49d7d62a4a42b22e68960bfd3c7c",
				AssociatedVariable = "",
				FieldName = "报警名称",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				Sort = 6
			}, new
			{
				Id = "d574d458ff66474aa9b8502fa22810f1",
				AssociatedVariable = "",
				FieldName = "报警信息",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				Sort = 7
			}, new
			{
				Id = "3e1d35a7e78349699c2ef57938f71934",
				AssociatedVariable = "",
				FieldName = "报警级别",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				Sort = 8
			});
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.FilingTableTrigger", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("AlarmPointIds").HasColumnType("TEXT").HasColumnName("alarm_point_ids");
			b.Property<string>("Condition").HasColumnType("TEXT").HasColumnName("condition");
			b.Property<int>("ConditionDetail").HasColumnType("INTEGER").HasColumnName("condition_detail");
			b.Property<DateTime>("EffectiveDateTime").HasColumnType("TEXT").HasColumnName("effective_date_time");
			b.Property<Guid>("FilingTableId").HasColumnType("TEXT").HasColumnName("filing_table_id");
			b.Property<bool>("FrequencyCheck").HasColumnType("INTEGER").HasColumnName("frequency_check");
			b.Property<int>("FrequencyUnit").HasColumnType("INTEGER").HasColumnName("frequency_unit");
			b.Property<int>("FrequencyValue").HasColumnType("INTEGER").HasColumnName("frequency_value");
			b.Property<bool>("MatchAll").HasColumnType("INTEGER").HasColumnName("match_all");
			b.Property<int>("TriggerType").HasColumnType("INTEGER").HasColumnName("trigger_type");
			b.HasKey("Id").HasName("pk_filing_table_triggers");
			b.ToTable("filing_table_triggers", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.Folder", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateDateTime").HasColumnType("TEXT").HasColumnName("create_date_time");
			b.Property<int>("Level").HasColumnType("INTEGER").HasColumnName("level");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<Guid>("ParentId").HasColumnType("TEXT").HasColumnName("parent_id");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.HasKey("Id").HasName("pk_folders");
			b.ToTable("folders", (string?)null);
			b.HasData(new
			{
				Id = new Guid("f620b182-7169-4563-98af-9d076c186163"),
				CreateDateTime = new DateTime(2022, 12, 19, 22, 22, 45, 478, DateTimeKind.Local).AddTicks(2575L),
				Level = 0,
				Name = "报警管理",
				ParentId = new Guid("00000000-0000-0000-0000-000000000000"),
				Sort = 1
			});
		});
		modelBuilder.Entity("CMS.Unit.MultipleLanguage.Models.Group", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<DateTime>("CreateDateTime").HasColumnType("TEXT").HasColumnName("create_date_time");
			b.Property<int>("Level").HasColumnType("INTEGER").HasColumnName("level");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<long>("ParentId").HasColumnType("INTEGER").HasColumnName("parent_id");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.HasKey("Id").HasName("pk_groups");
			b.ToTable("groups", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.MultipleLanguage.Models.LanguageList", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<DateTime>("CreateDateTime").HasColumnType("TEXT").HasColumnName("create_date_time");
			b.Property<bool>("Enable").HasColumnType("INTEGER").HasColumnName("enable");
			b.Property<string>("LanguageType").IsRequired().HasColumnType("TEXT")
				.HasColumnName("language_type");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.HasKey("Id").HasName("pk_language_lists");
			b.HasIndex("LanguageType").IsUnique().HasDatabaseName("ix_language_lists_language_type");
			b.ToTable("language_lists", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.MultipleLanguage.Models.Mapping", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("AttachmentId").IsRequired().HasColumnType("TEXT")
				.HasColumnName("attachment_id");
			b.Property<int>("MappingType").HasColumnType("INTEGER").HasColumnName("mapping_type");
			b.Property<long>("OriginalId").HasColumnType("INTEGER").HasColumnName("original_id");
			b.Property<string>("ProjectId").IsRequired().HasColumnType("TEXT")
				.HasColumnName("project_id");
			b.HasKey("Id").HasName("pk_view_mappings");
			b.HasIndex("OriginalId").HasDatabaseName("ix_view_mappings_original_id");
			b.HasIndex("OriginalId", "ProjectId", "AttachmentId", "MappingType").IsUnique().HasDatabaseName("ix_view_mappings_original_id_project_id_attachment_id_mapping_type");
			b.ToTable("view_mappings", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.MultipleLanguage.Models.Original", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<bool>("Automatic").HasColumnType("INTEGER").HasColumnName("automatic");
			b.Property<DateTime>("CreateDateTime").HasColumnType("TEXT").HasColumnName("create_date_time");
			b.Property<string>("Text").IsRequired().HasColumnType("TEXT")
				.HasColumnName("text");
			b.HasKey("Id").HasName("pk_originals");
			b.ToTable("originals", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.MultipleLanguage.Models.Page", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<long>("GroupId").HasColumnType("INTEGER").HasColumnName("group_id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.HasKey("Id").HasName("pk_pages");
			b.ToTable("pages", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.MultipleLanguage.Models.Translation", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<DateTime>("CreateDateTime").HasColumnType("TEXT").HasColumnName("create_date_time");
			b.Property<long>("LanguageListId").HasColumnType("INTEGER").HasColumnName("language_list_id");
			b.Property<long>("OriginalId").HasColumnType("INTEGER").HasColumnName("original_id");
			b.Property<string>("Text").HasColumnType("TEXT").HasColumnName("text");
			b.HasKey("Id").HasName("pk_translations");
			b.HasIndex("OriginalId", "LanguageListId").IsUnique().HasDatabaseName("ix_translations_original_id_language_list_id");
			b.ToTable("translations", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.View.Models.Entities.EventStore", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Key").HasColumnType("TEXT").HasColumnName("key");
			b.Property<string>("Value").HasColumnType("TEXT").HasColumnName("value");
			b.HasKey("Key").HasName("pk_event_stores");
			b.ToTable("event_stores", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.View.Models.Entities.ViewInfo", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("Content").IsRequired().HasColumnType("TEXT")
				.HasColumnName("content");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Permissions").HasColumnType("TEXT").HasColumnName("permissions");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_view_infos");
			b.ToTable("view_infos", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.View.Models.Entities.ViewNode", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<long?>("ParentId").HasColumnType("INTEGER").HasColumnName("parent_id");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<int>("Type").HasColumnType("INTEGER").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_view_nodes");
			b.ToTable("view_nodes", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.View.Models.Entities.ViewSettings", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Key").HasColumnType("TEXT").HasColumnName("key");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<string>("Value").IsRequired().HasColumnType("TEXT")
				.HasColumnName("value");
			b.HasKey("Key").HasName("pk_view_settings");
			b.ToTable("view_settings", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmPoint", (EntityTypeBuilder b) =>
		{
			b.HasOne("CMS.Unit.Alarm.Models.AlarmGroup", "AlarmGroup").WithMany().HasForeignKey("AlarmGroupId")
				.HasConstraintName("fk_alarm_points_alarm_groups_alarm_group_id");
			b.HasOne("CMS.Unit.Alarm.Models.AlarmLevel", "AlarmLevel").WithMany().HasForeignKey("AlarmLevelId")
				.HasConstraintName("fk_alarm_points_alarm_levels_alarm_level_id");
			b.Navigation("AlarmGroup");
			b.Navigation("AlarmLevel");
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmPoint_AlarmType", (EntityTypeBuilder b) =>
		{
			b.HasOne("CMS.Unit.Alarm.Models.AlarmPoint", null).WithMany("MidAlarmTypes").HasForeignKey("AlarmPointID")
				.OnDelete(DeleteBehavior.Cascade)
				.IsRequired()
				.HasConstraintName("fk_alarm_point_alarm_types_alarm_points_alarm_point_id");
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmRecordConfig", (EntityTypeBuilder b) =>
		{
			b.HasOne("CMS.Unit.Alarm.Models.AlarmPoint", "AlarmPoint").WithMany().HasForeignKey("AlarmPointId")
				.HasConstraintName("fk_alarm_record_configs_alarm_points_alarm_point_id");
			b.Navigation("AlarmPoint");
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmType", (EntityTypeBuilder b) =>
		{
			b.HasOne("CMS.Unit.Alarm.Models.AlarmPoint", null).WithMany("AlarmTypes").HasForeignKey("AlarmPointId")
				.HasConstraintName("fk_alarm_types_alarm_points_alarm_point_id");
			b.HasOne("CMS.Unit.Alarm.Models.AlarmTypeGroup", "AlarmTypeGroup").WithMany().HasForeignKey("AlarmTypeGroupId")
				.HasConstraintName("fk_alarm_types_alarm_type_groups_alarm_type_group_id");
			b.Navigation("AlarmTypeGroup");
		});
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmPoint", (EntityTypeBuilder b) =>
		{
			b.Navigation("AlarmTypes");
			b.Navigation("MidAlarmTypes");
		});
	}
}
