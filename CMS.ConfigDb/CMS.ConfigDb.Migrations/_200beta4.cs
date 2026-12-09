using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace CMS.ConfigDb.Migrations;

[DbContext(typeof(ConfigDbContext))]
[Migration("20221014070418_2.0.0-beta.4")]
public class _200beta4 : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("aggregate_table_fields", (ColumnsBuilder table) => new
		{
			id = table.Column<string>("TEXT"),
			aggregate_table_id = table.Column<Guid>("TEXT"),
			field_name = table.Column<string>("TEXT"),
			relative_field_id = table.Column<string>("TEXT"),
			formula = table.Column<string>("TEXT"),
			group_type = table.Column<int>("INTEGER"),
			handle_type = table.Column<int>("INTEGER"),
			field_type = table.Column<int>("INTEGER")
		}, null, table =>
		{
			table.PrimaryKey("pk_aggregate_table_fields", x => x.id);
		});
		migrationBuilder.CreateTable("aggregate_table_filters", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			aggregate_table_id = table.Column<Guid>("TEXT"),
			aggregate_table_field_id = table.Column<string>("TEXT"),
			condition_type = table.Column<int>("INTEGER"),
			content = table.Column<string>("TEXT"),
			custom_value = table.Column<int>("INTEGER"),
			custom_unit = table.Column<int>("INTEGER"),
			field_type = table.Column<int>("INTEGER")
		}, null, table =>
		{
			table.PrimaryKey("pk_aggregate_table_filters", x => x.id);
		});
		migrationBuilder.CreateTable("aggregate_tables", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			folder_id = table.Column<Guid>("TEXT"),
			relative_table_id = table.Column<Guid>("TEXT"),
			relative_type = table.Column<int>("INTEGER"),
			name = table.Column<string>("TEXT"),
			sort = table.Column<int>("INTEGER"),
			create_date_time = table.Column<DateTime>("TEXT"),
			pre_condition_type = table.Column<int>("INTEGER")
		}, null, table =>
		{
			table.PrimaryKey("pk_aggregate_tables", x => x.id);
		});
		migrationBuilder.CreateTable("filing_table_fields", (ColumnsBuilder table) => new
		{
			id = table.Column<string>("TEXT"),
			filing_table_id = table.Column<Guid>("TEXT"),
			field_name = table.Column<string>("TEXT"),
			field_type = table.Column<int>("INTEGER"),
			associated_variable = table.Column<string>("TEXT"),
			formula = table.Column<string>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_filing_table_fields", x => x.id);
		});
		migrationBuilder.CreateTable("filing_table_triggers", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			filing_table_id = table.Column<Guid>("TEXT"),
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
			table.PrimaryKey("pk_filing_table_triggers", x => x.id);
		});
		migrationBuilder.CreateTable("filing_tables", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			folder_id = table.Column<Guid>("TEXT"),
			name = table.Column<string>("TEXT"),
			sort = table.Column<int>("INTEGER"),
			create_date_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_filing_tables", x => x.id);
		});
		migrationBuilder.CreateTable("folders", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			name = table.Column<string>("TEXT"),
			parent_id = table.Column<Guid>("TEXT"),
			level = table.Column<int>("INTEGER"),
			sort = table.Column<int>("INTEGER"),
			create_date_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_folders", x => x.id);
		});
		migrationBuilder.CreateTable("shifts", (ColumnsBuilder table) => new
		{
			name = table.Column<string>("TEXT"),
			start_time = table.Column<string>("TEXT"),
			end_time = table.Column<string>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_shifts", x => x.name);
		});
		migrationBuilder.CreateTable("var_inner_groups", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			update_time = table.Column<DateTime>("TEXT"),
			sort = table.Column<int>("INTEGER"),
			name = table.Column<string>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_var_inner_groups", x => x.id);
		});
		migrationBuilder.CreateTable("var_inner_tags", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			type = table.Column<byte>("INTEGER"),
			init_type = table.Column<int>("INTEGER"),
			set_value = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			update_time = table.Column<DateTime>("TEXT"),
			group_id = table.Column<Guid>("TEXT"),
			name = table.Column<string>("TEXT"),
			description = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			string_length = table.Column<int>("INTEGER", null, null, rowVersion: false, null, nullable: true),
			history_archive = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true)
		}, null, table =>
		{
			table.PrimaryKey("pk_var_inner_tags", x => x.id);
		});
		migrationBuilder.CreateTable("var_io_devices", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			protocol_type = table.Column<byte>("INTEGER"),
			suppiler = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			model = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			parameters = table.Column<string>("TEXT"),
			update_time = table.Column<DateTime>("TEXT"),
			sort = table.Column<int>("INTEGER"),
			name = table.Column<string>("TEXT"),
			description = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true)
		}, null, table =>
		{
			table.PrimaryKey("pk_var_io_devices", x => x.id);
		});
		migrationBuilder.CreateTable("var_io_groups", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			device_id = table.Column<Guid>("TEXT"),
			update_time = table.Column<DateTime>("TEXT"),
			sort = table.Column<int>("INTEGER"),
			name = table.Column<string>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_var_io_groups", x => x.id);
		});
		migrationBuilder.CreateTable("var_io_tags", (ColumnsBuilder table) => new
		{
			id = table.Column<Guid>("TEXT"),
			device_id = table.Column<Guid>("TEXT"),
			type = table.Column<byte>("INTEGER"),
			address = table.Column<string>("TEXT"),
			zoom = table.Column<double>("REAL", null, null, rowVersion: false, null, nullable: true),
			digit = table.Column<int>("INTEGER", null, null, rowVersion: false, null, nullable: true),
			rule = table.Column<int>("INTEGER"),
			update_time = table.Column<DateTime>("TEXT"),
			group_id = table.Column<Guid>("TEXT"),
			name = table.Column<string>("TEXT"),
			description = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			string_length = table.Column<int>("INTEGER", null, null, rowVersion: false, null, nullable: true),
			history_archive = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true)
		}, null, table =>
		{
			table.PrimaryKey("pk_var_io_tags", x => x.id);
		});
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
		migrationBuilder.CreateTable("view_infos", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			content = table.Column<string>("TEXT"),
			permissions = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			update_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_view_infos", x => x.id);
		});
		migrationBuilder.CreateTable("view_nodes", (ColumnsBuilder table) => new
		{
			id = table.Column<long>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			parent_id = table.Column<long>("INTEGER", null, null, rowVersion: false, null, nullable: true),
			name = table.Column<string>("TEXT"),
			type = table.Column<int>("INTEGER"),
			sort = table.Column<int>("INTEGER"),
			update_time = table.Column<DateTime>("TEXT")
		}, null, table =>
		{
			table.PrimaryKey("pk_view_nodes", x => x.id);
		});
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("aggregate_table_fields");
		migrationBuilder.DropTable("aggregate_table_filters");
		migrationBuilder.DropTable("aggregate_tables");
		migrationBuilder.DropTable("filing_table_fields");
		migrationBuilder.DropTable("filing_table_triggers");
		migrationBuilder.DropTable("filing_tables");
		migrationBuilder.DropTable("folders");
		migrationBuilder.DropTable("shifts");
		migrationBuilder.DropTable("var_inner_groups");
		migrationBuilder.DropTable("var_inner_tags");
		migrationBuilder.DropTable("var_io_devices");
		migrationBuilder.DropTable("var_io_groups");
		migrationBuilder.DropTable("var_io_tags");
		migrationBuilder.DropTable("view_image_groups");
		migrationBuilder.DropTable("view_images");
		migrationBuilder.DropTable("view_infos");
		migrationBuilder.DropTable("view_nodes");
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "6.0.3");
		modelBuilder.Entity("CMS.Framework.Variable.Entities.VarInnerGroup", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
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
			b.Property<string>("Description").HasColumnType("TEXT").HasColumnName("description");
			b.Property<string>("Model").HasColumnType("TEXT").HasColumnName("model");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<string>("Parameters").IsRequired().HasColumnType("TEXT")
				.HasColumnName("parameters");
			b.Property<byte>("ProtocolType").HasColumnType("INTEGER").HasColumnName("protocol_type");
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
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.FilingTable", (EntityTypeBuilder b) =>
		{
			b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT")
				.HasColumnName("id");
			b.Property<DateTime>("CreateDateTime").HasColumnType("TEXT").HasColumnName("create_date_time");
			b.Property<Guid>("FolderId").HasColumnType("TEXT").HasColumnName("folder_id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.HasKey("Id").HasName("pk_filing_tables");
			b.ToTable("filing_tables", (string?)null);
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
			b.HasKey("Id").HasName("pk_filing_table_fields");
			b.ToTable("filing_table_fields", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.DataConfig.Models.FilingTableTrigger", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("Condition").IsRequired().HasColumnType("TEXT")
				.HasColumnName("condition");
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
		});
		modelBuilder.Entity("CMS.Unit.View.Models.Entities.ViewImage", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Key").HasMaxLength(256).HasColumnType("TEXT")
				.HasColumnName("key");
			b.Property<string>("Group").HasColumnType("TEXT").HasColumnName("group");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Key").HasName("pk_view_images");
			b.ToTable("view_images", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.View.Models.Entities.ViewImageGroup", (EntityTypeBuilder b) =>
		{
			b.Property<string>("Key").HasMaxLength(256).HasColumnType("TEXT")
				.HasColumnName("key");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Key").HasName("pk_view_image_groups");
			b.ToTable("view_image_groups", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.View.Models.Entities.ViewInfo", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("Content").IsRequired().HasColumnType("TEXT")
				.HasColumnName("content");
			b.Property<string>("Permissions").HasColumnType("TEXT").HasColumnName("permissions");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_view_infos");
			b.ToTable("view_infos", (string?)null);
		});
		modelBuilder.Entity("CMS.Unit.View.Models.Entities.ViewNode", (EntityTypeBuilder b) =>
		{
			b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER")
				.HasColumnName("id");
			b.Property<string>("Name").IsRequired().HasColumnType("TEXT")
				.HasColumnName("name");
			b.Property<long?>("ParentId").HasColumnType("INTEGER").HasColumnName("parent_id");
			b.Property<int>("Sort").HasColumnType("INTEGER").HasColumnName("sort");
			b.Property<int>("Type").HasColumnType("INTEGER").HasColumnName("type");
			b.Property<DateTime>("UpdateTime").HasColumnType("TEXT").HasColumnName("update_time");
			b.HasKey("Id").HasName("pk_view_nodes");
			b.ToTable("view_nodes", (string?)null);
		});
	}
}
