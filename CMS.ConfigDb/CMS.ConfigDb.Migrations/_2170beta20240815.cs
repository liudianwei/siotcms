using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CMS.ConfigDb.Migrations;

[DbContext(typeof(ConfigDbContext))]
[Migration("20240815091752_2.17.0-beta.20240815")]
public class _2170beta20240815 : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AddColumn<int>("db_operat_mode", "db_connection_items", "INTEGER", null, null, rowVersion: false, null, nullable: false, 0);
		migrationBuilder.AddColumn<string>("db_view_name", "db_connection_items", "TEXT", null, null, rowVersion: false, null, nullable: false, "");
		migrationBuilder.UpdateData("filing_table_fields", "id", "09639397b29c48f2939d54cc78586602", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "104d20d18aec41cc9bb21066579f2e85", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "1a40e517-dc04-4570-ac58-aa11e468bb13", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "1e8bbfb8-3d3b-4e03-9fc3-f543dee6f083", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "1fbcd14cf372416d8a637f65e7815042", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "208c49d7d62a4a42b22e68960bfd3c7c", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "27de6c1c038a4f16b09e9a009873eb17", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "3b8d3551-9f37-45fd-becf-0213cfdfca09", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "3e1d35a7e78349699c2ef57938f71934", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "44a1683f-656f-4ac8-a221-0874784f132a", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "638fc52f83d14f0f8076b223fa626cb5", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "76e62fce15174e60b8e06a9a79652a9b", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "8251c39bc1934b6b96e7fd82f315ba62", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "8c925d1d-ce03-4f3d-b132-4b329f6de54a", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "966236b2a2da48a18a3a96d5e5d55dab", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "9973cc1222f9437c8647ed66efe76179", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "9f1de9db-3586-4d8b-97a9-51f076ff6097", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "c669da55102f497fb9e1609099bf3c0d", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "d574d458ff66474aa9b8502fa22810f1", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "d9b0aa5b7ca5487b973e50711ccb4d21", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "e06e7965beab42d9af0e1ba49ef27ab2", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "e98c74ea7e69423e88ee83c33e19c1b9", "nullable", true);
		migrationBuilder.UpdateData("filing_table_fields", "id", "ebb7940c-185f-4965-9a0e-3ad52e017a5d", "nullable", true);
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropColumn("db_operat_mode", "db_connection_items");
		migrationBuilder.DropColumn("db_view_name", "db_connection_items");
		migrationBuilder.UpdateData("filing_table_fields", "id", "09639397b29c48f2939d54cc78586602", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "104d20d18aec41cc9bb21066579f2e85", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "1a40e517-dc04-4570-ac58-aa11e468bb13", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "1e8bbfb8-3d3b-4e03-9fc3-f543dee6f083", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "1fbcd14cf372416d8a637f65e7815042", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "208c49d7d62a4a42b22e68960bfd3c7c", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "27de6c1c038a4f16b09e9a009873eb17", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "3b8d3551-9f37-45fd-becf-0213cfdfca09", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "3e1d35a7e78349699c2ef57938f71934", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "44a1683f-656f-4ac8-a221-0874784f132a", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "638fc52f83d14f0f8076b223fa626cb5", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "76e62fce15174e60b8e06a9a79652a9b", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "8251c39bc1934b6b96e7fd82f315ba62", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "8c925d1d-ce03-4f3d-b132-4b329f6de54a", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "966236b2a2da48a18a3a96d5e5d55dab", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "9973cc1222f9437c8647ed66efe76179", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "9f1de9db-3586-4d8b-97a9-51f076ff6097", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "c669da55102f497fb9e1609099bf3c0d", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "d574d458ff66474aa9b8502fa22810f1", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "d9b0aa5b7ca5487b973e50711ccb4d21", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "e06e7965beab42d9af0e1ba49ef27ab2", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "e98c74ea7e69423e88ee83c33e19c1b9", "nullable", false);
		migrationBuilder.UpdateData("filing_table_fields", "id", "ebb7940c-185f-4965-9a0e-3ad52e017a5d", "nullable", false);
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "6.0.16");
		modelBuilder.Entity("CMS.ConfigDb.Entities.ProjectInfo", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Key").HasColumnType("TEXT").HasColumnName("key");
			b.Property<string>("Value").IsRequired().HasColumnType("TEXT")
				.HasColumnName("value");
			b.HasKey("Key").HasName("pk_project_infos");
			b.ToTable("project_infos", (string?)null);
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
			b.Property<int>("Delay").HasColumnType("INTEGER").HasColumnName("delay");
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
		modelBuilder.Entity("CMS.Unit.Alarm.Models.AlarmSaveFrequencyConfig", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<int>("Frequency").HasColumnType("INTEGER").HasColumnName("frequency");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_alarm_save_frequency_config");
			b.ToTable("alarm_save_frequency_config", (string?)null);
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
		modelBuilder.Entity("CMS.Unit.Connection.Models.CloudVariableItem", (EntityTypeBuilder b) =>
		{
			b.Property<Guid?>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<long?>("AddTime").HasColumnType("INTEGER").HasColumnName("add_time");
			b.Property<long>("ConnectionItemId").HasColumnType("INTEGER").HasColumnName("connection_item_id");
			b.Property<string>("CouldName").IsRequired().HasColumnType("TEXT")
				.HasColumnName("could_name");
			b.Property<string>("VariableName").IsRequired().HasColumnType("TEXT")
				.HasColumnName("variable_name");
			b.HasKey("Id").HasName("pk_cloud_variable_items");
			b.ToTable("cloud_variable_items", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Connection.Models.ConnectionItem", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<int>("AuthenticationType").HasColumnType("INTEGER").HasColumnName("authentication_type");
			b.Property<string>("ConfigParams").HasColumnType("json").HasColumnName("config_params");
			b.Property<int>("ConnectionType").HasColumnType("INTEGER").HasColumnName("connection_type");
			b.Property<string>("Database").HasColumnType("TEXT").HasColumnName("database");
			b.Property<string>("DatabasePath").HasColumnType("TEXT").HasColumnName("database_path");
			b.Property<int>("DatabaseType").HasColumnType("INTEGER").HasColumnName("database_type");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<byte[]>("Password").HasColumnType("BLOB").HasColumnName("password");
			b.Property<int?>("Port").HasColumnType("INTEGER").HasColumnName("port");
			b.Property<string>("Server").HasColumnType("TEXT").HasColumnName("server");
			b.Property<int>("Status").HasColumnType("INTEGER").HasColumnName("status");
			b.Property<string>("UserName").HasColumnType("TEXT").HasColumnName("user_name");
			b.HasKey("Id").HasName("pk_connection_items");
			b.ToTable("connection_items", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Connection.Models.Entities.DBConnectionItem", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<long>("ConnectionItemId").HasColumnType("INTEGER").HasColumnName("connection_item_id");
			b.Property<int>("DBOperatMode").HasColumnType("INTEGER").HasColumnName("db_operat_mode");
			b.Property<string>("DBViewName").IsRequired().HasColumnType("TEXT")
				.HasColumnName("db_view_name");
			b.Property<int>("ItemType").HasColumnType("INTEGER").HasColumnName("item_type");
			b.Property<string>("MappingTableName").IsRequired().HasColumnType("TEXT")
				.HasColumnName("mapping_table_name");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<string>("QuerySql").IsRequired().HasColumnType("TEXT")
				.HasColumnName("query_sql");
			b.Property<string>("Remark").IsRequired().HasColumnType("TEXT")
				.HasColumnName("remark");
			b.Property<int>("Status").HasColumnType("INTEGER").HasColumnName("status");
			b.Property<string>("TableFields").IsRequired().HasColumnType("TEXT")
				.HasColumnName("table_fields");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<string>("UpdaterId").IsRequired().HasColumnType("TEXT")
				.HasColumnName("updater_id");
			b.HasKey("Id").HasName("pk_db_connection_items");
			b.ToTable("db_connection_items", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Connection.Models.TableItem", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("Action").HasColumnType("TEXT").HasColumnName("action");
			b.Property<string>("BasicDatabaseTableName").HasColumnType("TEXT").HasColumnName("basic_database_table_name");
			b.Property<long>("ConnectionItemId").HasColumnType("INTEGER").HasColumnName("connection_item_id");
			b.Property<string>("Detail").HasColumnType("TEXT").HasColumnName("detail");
			b.Property<string>("Fields").HasColumnType("TEXT").HasColumnName("fields");
			b.Property<bool>("IsBasic").HasColumnType("INTEGER").HasColumnName("is_basic");
			b.Property<DateTime?>("LastErrorDateTime").HasColumnType("TEXT").HasColumnName("last_error_date_time");
			b.Property<string>("LastErrorMsg").HasColumnType("TEXT").HasColumnName("last_error_msg");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("PrevStatus").HasColumnType("INTEGER").HasColumnName("prev_status");
			b.Property<string>("QuerySql").HasColumnType("TEXT").HasColumnName("query_sql");
			b.Property<int>("Status").HasColumnType("INTEGER").HasColumnName("status");
			b.HasKey("Id").HasName("pk_table_items");
			b.ToTable("table_items", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Connection.Models.TableItemTrigger", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("AlarmPointIds").HasColumnType("TEXT").HasColumnName("alarm_point_ids");
			b.Property<string>("Condition").HasColumnType("TEXT").HasColumnName("condition");
			b.Property<int>("ConditionDetail").HasColumnType("INTEGER").HasColumnName("condition_detail");
			b.Property<string>("DeviceDataJson").HasColumnType("TEXT").HasColumnName("device_data_json");
			b.Property<DateTime?>("EffectiveDateTime").HasColumnType("TEXT").HasColumnName("effective_date_time");
			b.Property<bool>("FrequencyCheck").HasColumnType("INTEGER").HasColumnName("frequency_check");
			b.Property<int>("FrequencyUnit").HasColumnType("INTEGER").HasColumnName("frequency_unit");
			b.Property<int>("FrequencyValue").HasColumnType("INTEGER").HasColumnName("frequency_value");
			b.Property<bool>("MatchAll").HasColumnType("INTEGER").HasColumnName("match_all");
			b.Property<long>("TableItemId").HasColumnType("INTEGER").HasColumnName("table_item_id");
			b.Property<int>("TriggerType").HasColumnType("INTEGER").HasColumnName("trigger_type");
			b.HasKey("Id").HasName("pk_table_item_triggers");
			b.ToTable("table_item_triggers", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.AggregateTable", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateDateTime").HasColumnType("TEXT").HasColumnName("create_date_time");
			b.Property<bool>("Enable").HasColumnType("INTEGER").HasColumnName("enable");
			b.Property<string>("ExtendedHeaders").HasColumnType("TEXT").HasColumnName("extended_headers");
			b.Property<Guid>("FolderId").HasColumnType("TEXT").HasColumnName("folder_id");
			b.Property<int>("FunctionMode").HasColumnType("INTEGER").HasColumnName("function_mode");
			b.Property<string>("FunctionTypes").HasColumnType("TEXT").HasColumnName("function_types");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("OperationMode").HasColumnType("INTEGER").HasColumnName("operation_mode");
			b.Property<string>("OperationTypes").HasColumnType("TEXT").HasColumnName("operation_types");
			b.Property<int>("PreConditionType").HasColumnType("INTEGER").HasColumnName("pre_condition_type");
			b.Property<Guid>("RelativeTableId").HasColumnType("TEXT").HasColumnName("relative_table_id");
			b.Property<int>("RelativeType").HasColumnType("INTEGER").HasColumnName("relative_type");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<bool>("StorageConfig_BackupBeforeClear").HasColumnType("INTEGER").HasColumnName("storage_config_backup_before_clear");
			b.Property<string>("StorageConfig_BackupPath").IsRequired().HasColumnType("TEXT")
				.HasColumnName("storage_config_backup_path");
			b.Property<bool>("StorageConfig_EnableClear").HasColumnType("INTEGER").HasColumnName("storage_config_enable_clear");
			b.Property<int>("StorageConfig_RetentionUnit").HasColumnType("INTEGER").HasColumnName("storage_config_retention_unit");
			b.Property<int>("StorageConfig_RetentionValue").HasColumnType("INTEGER").HasColumnName("storage_config_retention_value");
			b.HasKey("Id").HasName("pk_aggregate_tables");
			b.ToTable("aggregate_tables", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.AggregateTableField", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Id").HasColumnType("TEXT").HasColumnName("id");
			b.Property<Guid>("AggregateTableId").HasColumnType("TEXT").HasColumnName("aggregate_table_id");
			b.Property<string>("DefaultValue").HasColumnType("TEXT").HasColumnName("default_value");
			b.Property<string>("FieldName").IsRequired().HasColumnType("TEXT")
				.HasColumnName("field_name");
			b.Property<int>("FieldType").HasColumnType("INTEGER").HasColumnName("field_type");
			b.Property<string>("Formula").IsRequired().HasColumnType("TEXT")
				.HasColumnName("formula");
			b.Property<int>("GroupType").HasColumnType("INTEGER").HasColumnName("group_type");
			b.Property<int>("HandleType").HasColumnType("INTEGER").HasColumnName("handle_type");
			b.Property<bool>("IsIndex").HasColumnType("INTEGER").HasColumnName("is_index");
			b.Property<int?>("Length").HasColumnType("INTEGER").HasColumnName("length");
			b.Property<bool>("Nullable").HasColumnType("INTEGER").HasColumnName("nullable");
			b.Property<int>("Order").HasColumnType("INTEGER").HasColumnName("order");
			b.Property<string>("RelativeFieldId").HasColumnType("TEXT").HasColumnName("relative_field_id");
			b.Property<string>("Remark").HasColumnType("TEXT").HasColumnName("remark");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.HasKey("Id").HasName("pk_aggregate_table_fields");
			b.ToTable("aggregate_table_fields", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.AggregateTableFilter", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("AggregateTableFieldId").HasColumnType("TEXT").HasColumnName("aggregate_table_field_id");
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
			b.Property<string>("Condition").HasColumnType("TEXT").HasColumnName("condition");
			b.Property<int>("ConditionDetail").HasColumnType("INTEGER").HasColumnName("condition_detail");
			b.Property<string>("DeviceDataJson").HasColumnType("TEXT").HasColumnName("device_data_json");
			b.Property<DateTime?>("EffectiveDateTime").HasColumnType("TEXT").HasColumnName("effective_date_time");
			b.Property<bool>("FrequencyCheck").HasColumnType("INTEGER").HasColumnName("frequency_check");
			b.Property<int>("FrequencyUnit").HasColumnType("INTEGER").HasColumnName("frequency_unit");
			b.Property<int>("FrequencyValue").HasColumnType("INTEGER").HasColumnName("frequency_value");
			b.Property<bool>("IsEnable").HasColumnType("INTEGER").HasColumnName("is_enable");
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
			b.Property<bool>("Enable").HasColumnType("INTEGER").HasColumnName("enable");
			b.Property<string>("ExtendedHeaders").HasColumnType("TEXT").HasColumnName("extended_headers");
			b.Property<Guid>("FolderId").HasColumnType("TEXT").HasColumnName("folder_id");
			b.Property<int>("FunctionMode").HasColumnType("INTEGER").HasColumnName("function_mode");
			b.Property<string>("FunctionTypes").HasColumnType("TEXT").HasColumnName("function_types");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("OperationMode").HasColumnType("INTEGER").HasColumnName("operation_mode");
			b.Property<string>("OperationTypes").HasColumnType("TEXT").HasColumnName("operation_types");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<bool>("StorageConfig_BackupBeforeClear").HasColumnType("INTEGER").HasColumnName("storage_config_backup_before_clear");
			b.Property<string>("StorageConfig_BackupPath").IsRequired().HasColumnType("TEXT")
				.HasColumnName("storage_config_backup_path");
			b.Property<bool>("StorageConfig_EnableClear").HasColumnType("INTEGER").HasColumnName("storage_config_enable_clear");
			b.Property<int>("StorageConfig_RetentionUnit").HasColumnType("INTEGER").HasColumnName("storage_config_retention_unit");
			b.Property<int>("StorageConfig_RetentionValue").HasColumnType("INTEGER").HasColumnName("storage_config_retention_value");
			b.Property<int>("TableType").HasColumnType("INTEGER").HasColumnName("table_type");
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
				CreateDateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				Enable = true,
				ExtendedHeaders = "[]",
				FolderId = new Guid("f620b182-7169-4563-98af-9d076c186163"),
				FunctionMode = 1,
				Name = "报警管理-实时表",
				OperationMode = 2,
				OperationTypes = "[7,8]",
				Sort = 1,
				StorageConfig_BackupBeforeClear = false,
				StorageConfig_BackupPath = "",
				StorageConfig_EnableClear = false,
				StorageConfig_RetentionUnit = 0,
				StorageConfig_RetentionValue = 0,
				TableType = 0
			}, new
			{
				Id = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				CacheConfig_ClearCache = "",
				CacheConfig_EnableCache = false,
				CacheConfig_QuantityLimit = 0,
				CacheConfig_TimeSpanLimit = 0,
				CacheConfig_TimeSpanLimitUnit = 0,
				CreateDateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				Enable = true,
				ExtendedHeaders = "[]",
				FolderId = new Guid("f620b182-7169-4563-98af-9d076c186163"),
				FunctionMode = 2,
				FunctionTypes = "[2]",
				Name = "报警管理-历史表",
				OperationMode = 2,
				OperationTypes = "[7,8]",
				Sort = 2,
				StorageConfig_BackupBeforeClear = false,
				StorageConfig_BackupPath = "",
				StorageConfig_EnableClear = false,
				StorageConfig_RetentionUnit = 0,
				StorageConfig_RetentionValue = 0,
				TableType = 0
			}, new
			{
				Id = new Guid("ce2a46c6-0432-4697-9ed9-fac28493c28c"),
				CacheConfig_ClearCache = "",
				CacheConfig_EnableCache = false,
				CacheConfig_QuantityLimit = 0,
				CacheConfig_TimeSpanLimit = 0,
				CacheConfig_TimeSpanLimitUnit = 0,
				CreateDateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				Enable = true,
				ExtendedHeaders = "[]",
				FolderId = new Guid("d42d7a4e-a5fd-4479-b3de-780a106dad18"),
				FunctionMode = 1,
				FunctionTypes = "[2]",
				Name = "配方记录",
				OperationMode = 2,
				OperationTypes = "[7]",
				Sort = 0,
				StorageConfig_BackupBeforeClear = false,
				StorageConfig_BackupPath = "",
				StorageConfig_EnableClear = false,
				StorageConfig_RetentionUnit = 0,
				StorageConfig_RetentionValue = 0,
				TableType = 0
			});
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.FilingTableField", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Id").HasColumnType("TEXT").HasColumnName("id");
			b.Property<string>("AssociatedVariable").IsRequired().HasColumnType("TEXT")
				.HasColumnName("associated_variable");
			b.Property<string>("DefaultValue").HasColumnType("TEXT").HasColumnName("default_value");
			b.Property<string>("FieldName").IsRequired().HasColumnType("TEXT")
				.HasColumnName("field_name");
			b.Property<int>("FieldType").HasColumnType("INTEGER").HasColumnName("field_type");
			b.Property<Guid>("FilingTableId").HasColumnType("TEXT").HasColumnName("filing_table_id");
			b.Property<string>("Formula").IsRequired().HasColumnType("TEXT")
				.HasColumnName("formula");
			b.Property<bool>("IsIndex").HasColumnType("INTEGER").HasColumnName("is_index");
			b.Property<int?>("Length").HasColumnType("INTEGER").HasColumnName("length");
			b.Property<bool>("Nullable").HasColumnType("INTEGER").HasColumnName("nullable");
			b.Property<int>("Order").HasColumnType("INTEGER").HasColumnName("order");
			b.Property<string>("Remark").HasColumnType("TEXT").HasColumnName("remark");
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
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 1
			}, new
			{
				Id = "9973cc1222f9437c8647ed66efe76179",
				AssociatedVariable = "",
				FieldName = "报警时间",
				FieldType = 3,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 2
			}, new
			{
				Id = "e06e7965beab42d9af0e1ba49ef27ab2",
				AssociatedVariable = "",
				FieldName = "状态",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 3
			}, new
			{
				Id = "d9b0aa5b7ca5487b973e50711ccb4d21",
				AssociatedVariable = "",
				FieldName = "报警组",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 4
			}, new
			{
				Id = "638fc52f83d14f0f8076b223fa626cb5",
				AssociatedVariable = "",
				FieldName = "报警名称",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 5
			}, new
			{
				Id = "8251c39bc1934b6b96e7fd82f315ba62",
				AssociatedVariable = "",
				FieldName = "报警信息",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 6
			}, new
			{
				Id = "1fbcd14cf372416d8a637f65e7815042",
				AssociatedVariable = "",
				FieldName = "报警级别",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 7
			}, new
			{
				Id = "1a40e517-dc04-4570-ac58-aa11e468bb13",
				AssociatedVariable = "",
				FieldName = "记录值",
				FieldType = 2,
				FilingTableId = new Guid("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 8
			}, new
			{
				Id = "27de6c1c038a4f16b09e9a009873eb17",
				AssociatedVariable = "",
				FieldName = "报警点ID",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 1
			}, new
			{
				Id = "966236b2a2da48a18a3a96d5e5d55dab",
				AssociatedVariable = "",
				FieldName = "报警时间",
				FieldType = 3,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 2
			}, new
			{
				Id = "76e62fce15174e60b8e06a9a79652a9b",
				AssociatedVariable = "",
				FieldName = "恢复时间",
				FieldType = 3,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 3
			}, new
			{
				Id = "09639397b29c48f2939d54cc78586602",
				AssociatedVariable = "",
				FieldName = "持续时间（s）",
				FieldType = 1,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 4
			}, new
			{
				Id = "e98c74ea7e69423e88ee83c33e19c1b9",
				AssociatedVariable = "",
				FieldName = "状态",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 5
			}, new
			{
				Id = "c669da55102f497fb9e1609099bf3c0d",
				AssociatedVariable = "",
				FieldName = "报警组",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 6
			}, new
			{
				Id = "208c49d7d62a4a42b22e68960bfd3c7c",
				AssociatedVariable = "",
				FieldName = "报警名称",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 7
			}, new
			{
				Id = "d574d458ff66474aa9b8502fa22810f1",
				AssociatedVariable = "",
				FieldName = "报警信息",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 8
			}, new
			{
				Id = "3e1d35a7e78349699c2ef57938f71934",
				AssociatedVariable = "",
				FieldName = "报警级别",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 9
			}, new
			{
				Id = "3b8d3551-9f37-45fd-becf-0213cfdfca09",
				AssociatedVariable = "",
				FieldName = "记录值",
				FieldType = 2,
				FilingTableId = new Guid("e342f0fa-977d-459a-97b2-f4fc4b36c7e4"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 10
			}, new
			{
				Id = "8c925d1d-ce03-4f3d-b132-4b329f6de54a",
				AssociatedVariable = "",
				FieldName = "配方集名称",
				FieldType = 2,
				FilingTableId = new Guid("ce2a46c6-0432-4697-9ed9-fac28493c28c"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 1
			}, new
			{
				Id = "9f1de9db-3586-4d8b-97a9-51f076ff6097",
				AssociatedVariable = "",
				FieldName = "配方集描述",
				FieldType = 2,
				FilingTableId = new Guid("ce2a46c6-0432-4697-9ed9-fac28493c28c"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 2
			}, new
			{
				Id = "1e8bbfb8-3d3b-4e03-9fc3-f543dee6f083",
				AssociatedVariable = "",
				FieldName = "配方名称",
				FieldType = 2,
				FilingTableId = new Guid("ce2a46c6-0432-4697-9ed9-fac28493c28c"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 3
			}, new
			{
				Id = "ebb7940c-185f-4965-9a0e-3ad52e017a5d",
				AssociatedVariable = "",
				FieldName = "使用状态",
				FieldType = 2,
				FilingTableId = new Guid("ce2a46c6-0432-4697-9ed9-fac28493c28c"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 4
			}, new
			{
				Id = "44a1683f-656f-4ac8-a221-0874784f132a",
				AssociatedVariable = "",
				FieldName = "配方ID",
				FieldType = 2,
				FilingTableId = new Guid("ce2a46c6-0432-4697-9ed9-fac28493c28c"),
				Formula = "",
				IsIndex = false,
				Nullable = true,
				Order = 0,
				Sort = 5
			});
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.FilingTableTrigger", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("AlarmPointIds").HasColumnType("TEXT").HasColumnName("alarm_point_ids");
			b.Property<string>("Condition").HasColumnType("TEXT").HasColumnName("condition");
			b.Property<int>("ConditionDetail").HasColumnType("INTEGER").HasColumnName("condition_detail");
			b.Property<string>("DeviceDataJson").HasColumnType("TEXT").HasColumnName("device_data_json");
			b.Property<DateTime>("EffectiveDateTime").HasColumnType("TEXT").HasColumnName("effective_date_time");
			b.Property<Guid>("FilingTableId").HasColumnType("TEXT").HasColumnName("filing_table_id");
			b.Property<bool>("FrequencyCheck").HasColumnType("INTEGER").HasColumnName("frequency_check");
			b.Property<int>("FrequencyUnit").HasColumnType("INTEGER").HasColumnName("frequency_unit");
			b.Property<int>("FrequencyValue").HasColumnType("INTEGER").HasColumnName("frequency_value");
			b.Property<bool>("MatchAll").HasColumnType("INTEGER").HasColumnName("match_all");
			b.Property<int>("TriggerType").HasColumnType("INTEGER").HasColumnName("trigger_type");
			b.Property<string>("Variables").HasColumnType("TEXT").HasColumnName("variables");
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
			b.Property<int>("OperationMode").HasColumnType("INTEGER").HasColumnName("operation_mode");
			b.Property<string>("OperationTypes").HasColumnType("TEXT").HasColumnName("operation_types");
			b.Property<Guid>("ParentId").HasColumnType("TEXT").HasColumnName("parent_id");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.HasKey("Id").HasName("pk_folders");
			b.ToTable("folders", (string?)null);
			b.HasData(new
			{
				Id = new Guid("f620b182-7169-4563-98af-9d076c186163"),
				CreateDateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				Level = 0,
				Name = "报警管理",
				OperationMode = 1,
				ParentId = new Guid("00000000-0000-0000-0000-000000000000"),
				Sort = 1
			}, new
			{
				Id = new Guid("d42d7a4e-a5fd-4479-b3de-780a106dad18"),
				CreateDateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				Level = 0,
				Name = "配方管理",
				OperationMode = 1,
				ParentId = new Guid("00000000-0000-0000-0000-000000000000"),
				Sort = 3
			});
		});
		modelBuilder.Entity("CMS.Unit.Formula.Models.Entities.Projects.Formula", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Id").HasColumnType("TEXT").HasColumnName("id");
			b.Property<string>("DynamicFields").HasColumnType("TEXT").HasColumnName("dynamic_fields");
			b.Property<string>("FormulaSetId").IsRequired().HasColumnType("TEXT")
				.HasColumnName("formula_set_id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<string>("UpdaterId").IsRequired().HasColumnType("TEXT")
				.HasColumnName("updater_id");
			b.HasKey("Id").HasName("pk_formulas");
			b.ToTable("formulas", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Formula.Models.Entities.Projects.FormulaIngredient", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Id").HasColumnType("TEXT").HasColumnName("id");
			b.Property<string>("FormulaSetId").IsRequired().HasColumnType("TEXT")
				.HasColumnName("formula_set_id");
			b.Property<string>("MaxValue").IsRequired().HasColumnType("TEXT")
				.HasColumnName("max_value");
			b.Property<string>("MinValue").IsRequired().HasColumnType("TEXT")
				.HasColumnName("min_value");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<string>("Remark").IsRequired().HasColumnType("TEXT")
				.HasColumnName("remark");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<string>("UpdaterId").IsRequired().HasColumnType("TEXT")
				.HasColumnName("updater_id");
			b.Property<string>("VariableName").IsRequired().HasColumnType("TEXT")
				.HasColumnName("variable_name");
			b.HasKey("Id").HasName("pk_formula_ingredients");
			b.ToTable("formula_ingredients", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Formula.Models.Entities.Projects.FormulaSet", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Id").HasColumnType("TEXT").HasColumnName("id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<string>("Remark").IsRequired().HasColumnType("TEXT")
				.HasColumnName("remark");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<string>("UpdaterId").IsRequired().HasColumnType("TEXT")
				.HasColumnName("updater_id");
			b.HasKey("Id").HasName("pk_formula_sets");
			b.ToTable("formula_sets", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.HistoricArchive.Models.HistoricFolder", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateDateTime").HasColumnType("TEXT").HasColumnName("create_date_time");
			b.Property<string>("Name").HasColumnType("TEXT").HasColumnName("name");
			b.HasKey("Id").HasName("pk_historic_folders");
			b.ToTable("historic_folders", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.HistoricArchive.Models.HistoricGroup", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<string>("ArchiveSetting").HasColumnType("TEXT").HasColumnName("archive_setting");
			b.Property<DateTime>("CreateDateTime").HasColumnType("TEXT").HasColumnName("create_date_time");
			b.Property<Guid>("FolderId").HasColumnType("TEXT").HasColumnName("folder_id");
			b.Property<string>("Name").HasColumnType("TEXT").HasColumnName("name");
			b.Property<string>("StorageSetting").HasColumnType("TEXT").HasColumnName("storage_setting");
			b.HasKey("Id").HasName("pk_historic_groups");
			b.ToTable("historic_groups", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.HistoricArchive.Models.VarArchiveMapping", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("ArchiveSetting").HasColumnType("TEXT").HasColumnName("archive_setting");
			b.Property<Guid>("HistoricGroupId").HasColumnType("TEXT").HasColumnName("historic_group_id");
			b.Property<bool>("MapToHistoricGroup").HasColumnType("INTEGER").HasColumnName("map_to_historic_group");
			b.Property<long>("VarId").HasColumnType("INTEGER").HasColumnName("var_id");
			b.HasKey("Id").HasName("pk_var_archive_mappings");
			b.HasIndex("HistoricGroupId").HasDatabaseName("ix_var_archive_mappings_historic_group_id");
			b.HasIndex("VarId").IsUnique().HasDatabaseName("ix_var_archive_mappings_var_id");
			b.ToTable("var_archive_mappings", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.InterconnectionConfig.Models.ApiConfig", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<Guid>("ApiServiceId").HasColumnType("TEXT").HasColumnName("api_service_id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Description").HasColumnType("TEXT").HasColumnName("description");
			b.Property<string>("Method").IsRequired().HasColumnType("TEXT")
				.HasColumnName("method");
			b.Property<bool>("Mocked").HasColumnType("INTEGER").HasColumnName("mocked");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<string>("RequestBodyExample").HasColumnType("TEXT").HasColumnName("request_body_example");
			b.Property<string>("RequestContentType").HasColumnType("TEXT").HasColumnName("request_content_type");
			b.Property<string>("ResponseBodyExample").HasColumnType("TEXT").HasColumnName("response_body_example");
			b.Property<string>("ResponseContentType").HasColumnType("TEXT").HasColumnName("response_content_type");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<string>("Url").IsRequired().HasColumnType("TEXT")
				.HasColumnName("url");
			b.HasKey("Id").HasName("pk_api_configs");
			b.ToTable("api_configs", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.InterconnectionConfig.Models.ApiParameter", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<Guid>("ApiId").HasColumnType("TEXT").HasColumnName("api_id");
			b.Property<bool>("AttributesEnabled").HasColumnType("INTEGER").HasColumnName("attributes_enabled");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("DataType").IsRequired().HasColumnType("TEXT")
				.HasColumnName("data_type");
			b.Property<string>("Description").HasColumnType("TEXT").HasColumnName("description");
			b.Property<bool>("Disabled").HasColumnType("INTEGER").HasColumnName("disabled");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<Guid?>("ParentId").HasColumnType("TEXT").HasColumnName("parent_id");
			b.Property<string>("Position").IsRequired().HasColumnType("TEXT")
				.HasColumnName("position");
			b.Property<bool>("Request").HasColumnType("INTEGER").HasColumnName("request");
			b.Property<bool>("Required").HasColumnType("INTEGER").HasColumnName("required");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<bool>("Systematic").HasColumnType("INTEGER").HasColumnName("systematic");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<string>("Value").HasColumnType("TEXT").HasColumnName("value");
			b.Property<string>("ValueExample").HasColumnType("TEXT").HasColumnName("value_example");
			b.HasKey("Id").HasName("pk_api_parameters");
			b.ToTable("api_parameters", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.InterconnectionConfig.Models.ApiServiceConfig", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<int>("ApiType").HasColumnType("INTEGER").HasColumnName("api_type");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Description").HasColumnType("TEXT").HasColumnName("description");
			b.Property<bool>("Enabled").HasColumnType("INTEGER").HasColumnName("enabled");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("RetryCount").HasColumnType("INTEGER").HasColumnName("retry_count");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<int>("TimeoutDuration").HasColumnType("INTEGER").HasColumnName("timeout_duration");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<string>("Url").IsRequired().HasColumnType("TEXT")
				.HasColumnName("url");
			b.HasKey("Id").HasName("pk_api_service_configs");
			b.ToTable("api_service_configs", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.InterconnectionConfig.Models.GlobalParameter", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<Guid>("ApiServiceId").HasColumnType("TEXT").HasColumnName("api_service_id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("DataType").IsRequired().HasColumnType("TEXT")
				.HasColumnName("data_type");
			b.Property<string>("Description").HasColumnType("TEXT").HasColumnName("description");
			b.Property<bool>("Enabled").HasColumnType("INTEGER").HasColumnName("enabled");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<string>("Position").IsRequired().HasColumnType("TEXT")
				.HasColumnName("position");
			b.Property<bool>("Required").HasColumnType("INTEGER").HasColumnName("required");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<string>("Value").HasColumnType("TEXT").HasColumnName("value");
			b.Property<string>("ValueExample").HasColumnType("TEXT").HasColumnName("value_example");
			b.HasKey("Id").HasName("pk_global_parameters");
			b.ToTable("global_parameters", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.InterconnectionConfig.Models.GlobalParameterAdjust", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<Guid>("ApiId").HasColumnType("TEXT").HasColumnName("api_id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<bool>("Enabled").HasColumnType("INTEGER").HasColumnName("enabled");
			b.Property<Guid>("GlobalParameterId").HasColumnType("TEXT").HasColumnName("global_parameter_id");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_global_parameter_adjusts");
			b.ToTable("global_parameter_adjusts", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.InterconnectionConfig.Models.ParameterAttribute", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<Guid>("ParameterId").HasColumnType("TEXT").HasColumnName("parameter_id");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<string>("Value").HasColumnType("TEXT").HasColumnName("value");
			b.HasKey("Id").HasName("pk_parameter_attributes");
			b.ToTable("parameter_attributes", (string?)null);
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
			b.HasKey("Id").HasName("pk_view_mappings");
			b.HasIndex("OriginalId", "AttachmentId", "MappingType").IsUnique().HasDatabaseName("ix_view_mappings_original_id_attachment_id_mapping_type");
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
		modelBuilder.Entity("CMS.Unit.Peripheral.Models.Peripheral", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<bool>("Enable").HasColumnType("INTEGER").HasColumnName("enable");
			b.Property<string>("HandlerId").IsRequired().HasMaxLength(128)
				.HasColumnType("TEXT")
				.HasColumnName("handler_id");
			b.Property<bool>("ListenAll").HasColumnType("INTEGER").HasColumnName("listen_all");
			b.Property<string>("Name").IsRequired().HasMaxLength(128)
				.HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<string>("Paramters").HasColumnType("TEXT").HasColumnName("paramters");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_peripherals");
			b.ToTable("peripherals", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Peripheral.Models.PeripheralCapability", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("Addition").HasColumnType("TEXT").HasColumnName("addition");
			b.Property<string>("CapabilityId").IsRequired().HasMaxLength(128)
				.HasColumnType("TEXT")
				.HasColumnName("capability_id");
			b.Property<string>("CapabilityName").IsRequired().HasMaxLength(128)
				.HasColumnType("TEXT")
				.HasColumnName("capability_name");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<bool>("Listen").HasColumnType("INTEGER").HasColumnName("listen");
			b.Property<int>("PeripheralId").HasColumnType("INTEGER").HasColumnName("peripheral_id");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_peripheral_capabilities");
			b.ToTable("peripheral_capabilities", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Scripts.Models.Entities.ScriptsInfo", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("Content").IsRequired().HasColumnType("TEXT")
				.HasColumnName("content");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<bool?>("HasEvent").HasColumnType("INTEGER").HasColumnName("has_event");
			b.Property<string>("Permissions").HasColumnType("TEXT").HasColumnName("permissions");
			b.Property<string>("Statistics").HasColumnType("TEXT").HasColumnName("statistics");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_scripts_infos");
			b.ToTable("scripts_infos", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Scripts.Models.Entities.ScriptsNode", (EntityTypeBuilder b) =>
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
			b.HasKey("Id").HasName("pk_scripts_nodes");
			b.ToTable("scripts_nodes", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Scripts.Models.Entities.ScriptsResource", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Key").HasColumnType("TEXT").HasColumnName("key");
			b.Property<byte[]>("Content").IsRequired().HasColumnType("BLOB")
				.HasColumnName("content");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Type").HasColumnType("INTEGER").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Key").HasName("pk_scripts_resources");
			b.ToTable("scripts_resources", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Scripts.Models.Entities.ScriptsSettings", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Key").HasColumnType("TEXT").HasColumnName("key");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.Property<string>("Value").IsRequired().HasColumnType("TEXT")
				.HasColumnName("value");
			b.HasKey("Key").HasName("pk_scripts_settings");
			b.ToTable("scripts_settings", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Variable.Models.Entities.VarGroup", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<int>("TunnelId").HasColumnType("INTEGER").HasColumnName("tunnel_id");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_var_groups");
			b.ToTable("var_groups", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Variable.Models.Entities.VarInterval", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<bool>("Enable").HasColumnType("INTEGER").HasColumnName("enable");
			b.Property<int>("Interval").HasColumnType("INTEGER").HasColumnName("interval");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<int>("TunnelId").HasColumnType("INTEGER").HasColumnName("tunnel_id");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_var_intervals");
			b.ToTable("var_intervals", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.Variable.Models.Entities.VarTag", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("Config").HasColumnType("TEXT").HasColumnName("config");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<uint>("DataType").HasColumnType("INTEGER").HasColumnName("data_type");
			b.Property<string>("Description").HasColumnType("TEXT").HasColumnName("description");
			b.Property<int?>("GroupId").HasColumnType("INTEGER").HasColumnName("group_id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("ScopeType").HasColumnType("INTEGER").HasColumnName("scope_type");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<int>("TunnelId").HasColumnType("INTEGER").HasColumnName("tunnel_id");
			b.Property<int>("Type").HasColumnType("INTEGER").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_var_tags");
			b.ToTable("var_tags", (string?)null);
			b.HasData(new
			{
				Id = 1,
				Config = "{\"scopeType\":0,\"initType\":0,\"setValue\":null,\"exitValue\":null,\"readWriteMode\":1}",
				CreateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				DataType = 2048u,
				Description = "Variable:SysVarDesc:System_Date",
				Name = "System_Date",
				ScopeType = 0,
				Sort = 1,
				TunnelId = 1,
				Type = 2,
				UpdateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			}, new
			{
				Id = 2,
				Config = "{\"scopeType\":0,\"initType\":0,\"setValue\":null,\"exitValue\":null,\"readWriteMode\":1}",
				CreateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				DataType = 4096u,
				Description = "Variable:SysVarDesc:System_Time",
				Name = "System_Time",
				ScopeType = 0,
				Sort = 2,
				TunnelId = 1,
				Type = 2,
				UpdateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			}, new
			{
				Id = 3,
				Config = "{\"scopeType\":0,\"initType\":0,\"setValue\":null,\"exitValue\":null,\"readWriteMode\":1}",
				CreateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				DataType = 8192u,
				Description = "Variable:SysVarDesc:System_DateTime",
				Name = "System_DateTime",
				ScopeType = 0,
				Sort = 3,
				TunnelId = 1,
				Type = 2,
				UpdateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			}, new
			{
				Id = 4,
				Config = "{\"scopeType\":0,\"initType\":0,\"setValue\":null,\"exitValue\":null,\"readWriteMode\":1}",
				CreateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				DataType = 16384u,
				Description = "Variable:SysVarDesc:System_Shift",
				Name = "System_Shift",
				ScopeType = 0,
				Sort = 4,
				TunnelId = 1,
				Type = 2,
				UpdateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			}, new
			{
				Id = 5,
				Config = "{\"scopeType\":0,\"initType\":0,\"setValue\":null,\"exitValue\":null,\"readWriteMode\":1}",
				CreateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				DataType = 2048u,
				Description = "Variable:SysVarDesc:System_ShiftDate",
				Name = "System_ShiftDate",
				ScopeType = 0,
				Sort = 5,
				TunnelId = 1,
				Type = 2,
				UpdateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			}, new
			{
				Id = -1,
				Config = "{\"scopeType\":1,\"initType\":0,\"setValue\":null,\"exitValue\":null,\"readWriteMode\":1}",
				CreateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				DataType = 16384u,
				Description = "Variable:SysVarDesc:Client_LoginUser",
				Name = "Client_LoginUser",
				ScopeType = 1,
				Sort = 6,
				TunnelId = 1,
				Type = 2,
				UpdateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			}, new
			{
				Id = -2,
				Config = "{\"scopeType\":1,\"initType\":0,\"setValue\":null,\"exitValue\":null,\"readWriteMode\":1}",
				CreateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				DataType = 16384u,
				Description = "Variable:SysVarDesc:Client_LoginUserRole",
				Name = "Client_LoginUserRole",
				ScopeType = 1,
				Sort = 7,
				TunnelId = 1,
				Type = 2,
				UpdateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			}, new
			{
				Id = -3,
				Config = "{\"scopeType\":1,\"initType\":0,\"setValue\":null,\"exitValue\":null,\"readWriteMode\":1}",
				CreateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				DataType = 16384u,
				Description = "Variable:SysVarDesc:Client_Type",
				Name = "Client_Type",
				ScopeType = 1,
				Sort = 8,
				TunnelId = 1,
				Type = 2,
				UpdateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			}, new
			{
				Id = -4,
				Config = "{\"scopeType\":1,\"initType\":0,\"setValue\":null,\"exitValue\":null,\"readWriteMode\":1}",
				CreateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				DataType = 16384u,
				Description = "Variable:SysVarDesc:Client_IP",
				Name = "Client_IP",
				ScopeType = 1,
				Sort = 9,
				TunnelId = 1,
				Type = 2,
				UpdateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			});
		});
		modelBuilder.Entity("CMS.Unit.Variable.Models.Entities.VarTunnel", (EntityTypeBuilder b) =>
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("Config").HasColumnType("TEXT").HasColumnName("config");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Description").HasColumnType("TEXT").HasColumnName("description");
			b.Property<bool>("Enable").HasColumnType("INTEGER").HasColumnName("enable");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int?>("ParentId").HasColumnType("INTEGER").HasColumnName("parent_id");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<int>("Type").HasColumnType("INTEGER").HasColumnName("type");
			b.Property<string>("TypeTag").HasColumnType("TEXT").HasColumnName("type_tag");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_var_tunnels");
			b.ToTable("var_tunnels", (string?)null);
			b.HasData(new
			{
				Id = 1,
				CreateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
				Enable = true,
				Name = "系统变量",
				Sort = 0,
				Type = 2,
				UpdateTime = new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
			});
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
			b.Property<bool?>("HasEvent").HasColumnType("INTEGER").HasColumnName("has_event");
			b.Property<string>("Permissions").HasColumnType("TEXT").HasColumnName("permissions");
			b.Property<string>("Statistics").HasColumnType("TEXT").HasColumnName("statistics");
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
		modelBuilder.Entity("CMS.Unit.View.Models.Entities.ViewResource", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Key").HasColumnType("TEXT").HasColumnName("key");
			b.Property<byte[]>("Content").IsRequired().HasColumnType("BLOB")
				.HasColumnName("content");
			b.Property<DateTime>("CreateTime").HasColumnType("TEXT").HasColumnName("create_time");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Type").HasColumnType("INTEGER").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Key").HasName("pk_view_resources");
			b.ToTable("view_resources", (string?)null);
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
