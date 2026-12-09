using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.ConfigDb.Entities;
using CMS.Framework.Variable;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Base.Core.Models;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Entities;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Models.Enums.Apis;
using CMS.Unit.Connection.Models.Utils;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DeviceStats.Models.Consts;
using CMS.Unit.DeviceStats.Models.Entities;
using CMS.Unit.DeviceStats.Models.Enums;
using CMS.Unit.Formula.Models.Entities;
using CMS.Unit.Formula.Models.Entities.Projects;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.Peripheral.Models;
using CMS.Unit.ScheduledTask.Models.Entities;
using CMS.Unit.Scripts.Models.Entities;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.View.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;

namespace CMS.ConfigDb;

public class ConfigDbContext : DbContext
{
	public DbSet<ProjectInfo> ProjectInfos => Set<ProjectInfo>();

	public DbSet<ViewNode> ViewNodes => Set<ViewNode>();

	public DbSet<ViewInfo> ViewInfos => Set<ViewInfo>();

	public DbSet<ViewSettings> ViewSettings => Set<ViewSettings>();

	public DbSet<ViewResource> ViewResources => Set<ViewResource>();

	public DbSet<EventStore> EventStores => Set<EventStore>();

	public DbSet<VarTunnel> VarTunnels => Set<VarTunnel>();

	public DbSet<VarGroup> VarGroups => Set<VarGroup>();

	public DbSet<VarTag> VarTags => Set<VarTag>();

	public DbSet<VarRefType> VarRefTypes => Set<VarRefType>();

	public DbSet<VarRefTypeTemplate> VarRefTypeTemplates => Set<VarRefTypeTemplate>();

	public DbSet<VarInterval> VarIntervals => Set<VarInterval>();

	public DbSet<VarHeartbeat> VarHeartbeats => Set<VarHeartbeat>();

	public DbSet<Shift> Shifts => Set<Shift>();

	public DbSet<ShiftTemplate> ShiftTemplates => Set<ShiftTemplate>();

	public DbSet<ShiftTemplateItem> ShiftTemplateItems => Set<ShiftTemplateItem>();

	public DbSet<Folder> Folders => Set<Folder>();

	public DbSet<FilingTable> FilingTables => Set<FilingTable>();

	public DbSet<FilingTableField> FilingTableFields => Set<FilingTableField>();

	public DbSet<FilingTableTrigger> FilingTableTriggers => Set<FilingTableTrigger>();

	public DbSet<AggregateTable> AggregateTables => Set<AggregateTable>();

	public DbSet<AggregateTableField> AggregateTableFields => Set<AggregateTableField>();

	public DbSet<AggregateTableFilter> AggregateTableFilters => Set<AggregateTableFilter>();

	public DbSet<AggregateTableTrigger> AggregateTableTriggers => Set<AggregateTableTrigger>();

	public DbSet<AlarmFolder> AlarmFolders => Set<AlarmFolder>();

	public DbSet<AlarmGroup> AlarmGroups => Set<AlarmGroup>();

	public DbSet<AlarmLevel> AlarmLevels => Set<AlarmLevel>();

	public DbSet<AlarmPoint> AlarmPoints => Set<AlarmPoint>();

	public DbSet<AlarmPoint_AlarmType> AlarmPoint_AlarmTypes => Set<AlarmPoint_AlarmType>();

	public DbSet<AlarmRecordConfig> AlarmRecordConfigs => Set<AlarmRecordConfig>();

	public DbSet<AlarmType> AlarmTypes => Set<AlarmType>();

	public DbSet<AlarmTypeGroup> AlarmTypeGroups => Set<AlarmTypeGroup>();

	public DbSet<AlarmSaveFrequencyConfig> AlarmSaveFrequencyConfig => Set<AlarmSaveFrequencyConfig>();

	public DbSet<AlarmProcessValueConfig> AlarmProcessValueConfigs => Set<AlarmProcessValueConfig>();

	public DbSet<AlarmPointProcessValue> AlarmPointProcessValues => Set<AlarmPointProcessValue>();

	public DbSet<LanguageList> LanguageLists => Set<LanguageList>();

	public DbSet<Group> Groups => Set<Group>();

	public DbSet<Page> Pages => Set<Page>();

	public DbSet<Original> Originals => Set<Original>();

	public DbSet<Translation> Translations => Set<Translation>();

	public DbSet<Mapping> ViewMappings => Set<Mapping>();

	public DbSet<TranslationEngine> TranslationEngines => Set<TranslationEngine>();

	public DbSet<ConnectionItem> ConnectionItems => Set<ConnectionItem>();

	public DbSet<CloudVariableItem> CloudVariableItems => Set<CloudVariableItem>();

	public DbSet<TableItem> TableItems => Set<TableItem>();

	public DbSet<TableItemTrigger> TableItemTriggers => Set<TableItemTrigger>();

	public DbSet<HistoricFolder> HistoricFolders => Set<HistoricFolder>();

	public DbSet<HistoricGroup> HistoricGroups => Set<HistoricGroup>();

	public DbSet<VarArchiveMapping> VarArchiveMappings => Set<VarArchiveMapping>();

	public DbSet<ScriptsNode> ScriptsNodes => Set<ScriptsNode>();

	public DbSet<ScriptsInfo> ScriptsInfos => Set<ScriptsInfo>();

	public DbSet<ScriptsSettings> ScriptsSettings => Set<ScriptsSettings>();

	public DbSet<ScriptsResource> ScriptsResources => Set<ScriptsResource>();

	public DbSet<Peripheral> Peripherals => Set<Peripheral>();

	public DbSet<PeripheralCapability> PeripheralCapabilities => Set<PeripheralCapability>();

	public DbSet<ApiServiceConfig> ApiServiceConfigs => Set<ApiServiceConfig>();

	public DbSet<ApiConfig> ApiConfigs => Set<ApiConfig>();

	public DbSet<GlobalParameter> GlobalParameters => Set<GlobalParameter>();

	public DbSet<GlobalParameterAdjust> GlobalParameterAdjusts => Set<GlobalParameterAdjust>();

	public DbSet<ApiParameter> ApiParameters => Set<ApiParameter>();

	public DbSet<ParameterAttribute> ParameterAttributes => Set<ParameterAttribute>();

	public DbSet<DBConnectionItem> DBConnectionItems => Set<DBConnectionItem>();

	public DbSet<FormulaSet> FormulaSets => Set<FormulaSet>();

	public DbSet<FormulaIngredient> FormulaIngredients => Set<FormulaIngredient>();

	public DbSet<Formula> Formulas => Set<Formula>();

	public DbSet<DeviceStatsSetting> DeviceStatsSettings => Set<DeviceStatsSetting>();

	public DbSet<DeviceType> DeviceTypes => Set<DeviceType>();

	public DbSet<DeviceTypeItem> DeviceTypeItems => Set<DeviceTypeItem>();

	public DbSet<DeviceState> DeviceStates => Set<DeviceState>();

	public DbSet<DeviceStatsInfo> DeviceStatsInfos => Set<DeviceStatsInfo>();

	public DbSet<StateType> StateTypes => Set<StateType>();

	public DbSet<StateReason> StateReasons => Set<StateReason>();

	public DbSet<ScheduledTask> ScheduledTasks => Set<ScheduledTask>();

	public ConfigDbContext(DbContextOptions<ConfigDbContext> options)
		: base(options)
	{
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		optionsBuilder.UseSnakeCaseNamingConvention();
		base.OnConfiguring(optionsBuilder);
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<LanguageList>().HasIndex((LanguageList _) => _.LanguageType).IsUnique();
		modelBuilder.Entity<Translation>().HasIndex((Translation _) => new { _.OriginalId, _.LanguageListId }).IsUnique();
		modelBuilder.Entity<Mapping>().HasIndex((Mapping _) => new { _.OriginalId, _.AttachmentId, _.MappingType }).IsUnique();
		modelBuilder.Entity<Folder>().Property((Folder e) => e.OperationTypes).HasConversion((ICollection<FolderOperationType> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<List<FolderOperationType>>(v), new ValueComparer<ICollection<FolderOperationType>>((ICollection<FolderOperationType> c1, ICollection<FolderOperationType> c2) => (c1 == null || c2 == null) ? false : c1.SequenceEqual(c2), (ICollection<FolderOperationType> c) => (c == null) ? 0 : c.Aggregate(0, (int a, FolderOperationType v) => HashCode.Combine(a, v.GetHashCode())), (ICollection<FolderOperationType> c) => (c == null) ? null : c.ToList()));
		modelBuilder.Entity<FilingTable>().Property((FilingTable e) => e.OperationTypes).HasConversion((ICollection<OperationType> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<List<OperationType>>(v), new ValueComparer<ICollection<OperationType>>((ICollection<OperationType> c1, ICollection<OperationType> c2) => (c1 == null || c2 == null) ? false : c1.SequenceEqual(c2), (ICollection<OperationType> c) => (c == null) ? 0 : c.Aggregate(0, (int a, OperationType v) => HashCode.Combine(a, v.GetHashCode())), (ICollection<OperationType> c) => (c == null) ? null : c.ToList()));
		modelBuilder.Entity<FilingTable>().Property((FilingTable e) => e.FunctionTypes).HasConversion((ICollection<FilingTableFunctionType> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<List<FilingTableFunctionType>>(v), new ValueComparer<ICollection<FilingTableFunctionType>>((ICollection<FilingTableFunctionType> c1, ICollection<FilingTableFunctionType> c2) => (c1 == null || c2 == null) ? false : c1.SequenceEqual(c2), (ICollection<FilingTableFunctionType> c) => (c == null) ? 0 : c.Aggregate(0, (int a, FilingTableFunctionType v) => HashCode.Combine(a, v.GetHashCode())), (ICollection<FilingTableFunctionType> c) => (c == null) ? null : c.ToList()));
		modelBuilder.Entity<FilingTable>().Property((FilingTable e) => e.ExtendedHeaders).HasConversion((ICollection<string> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v), new ValueComparer<ICollection<string>>((ICollection<string> c1, ICollection<string> c2) => (c1 == null || c2 == null) ? false : c1.SequenceEqual(c2), (ICollection<string> c) => (c == null) ? 0 : c.Aggregate(0, (int a, string v) => HashCode.Combine(a, v.GetHashCode())), (ICollection<string> c) => (c == null) ? null : c.ToList()));
		modelBuilder.Entity<FilingTableTrigger>().Property((FilingTableTrigger e) => e.AlarmPointIds).HasConversion((ICollection<Guid> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<List<Guid>>(v), new ValueComparer<ICollection<Guid>>((ICollection<Guid> c1, ICollection<Guid> c2) => (c1 == null || c2 == null) ? false : c1.SequenceEqual(c2), (ICollection<Guid> c) => (c == null) ? 0 : c.Aggregate(0, (int a, Guid v) => HashCode.Combine(a, ((object)v).GetHashCode())), (ICollection<Guid> c) => (c == null) ? null : c.ToList()));
		modelBuilder.Entity<FilingTableTrigger>().Property((FilingTableTrigger e) => e.Variables).HasConversion((IList<string> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v), new ValueComparer<IList<string>>((IList<string> c1, IList<string> c2) => (c1 == null || c2 == null) ? false : c1.SequenceEqual(c2), (IList<string> c) => (c == null) ? 0 : c.Aggregate(0, (int a, string v) => HashCode.Combine(a, v.GetHashCode())), (IList<string> c) => (c == null) ? null : c.ToList()));
		modelBuilder.Entity<AggregateTable>().Property((AggregateTable e) => e.OperationTypes).HasConversion((ICollection<OperationType> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<List<OperationType>>(v), new ValueComparer<ICollection<OperationType>>((ICollection<OperationType> c1, ICollection<OperationType> c2) => (c1 == null || c2 == null) ? false : c1.SequenceEqual(c2), (ICollection<OperationType> c) => (c == null) ? 0 : c.Aggregate(0, (int a, OperationType v) => HashCode.Combine(a, v.GetHashCode())), (ICollection<OperationType> c) => (c == null) ? null : c.ToList()));
		modelBuilder.Entity<AggregateTable>().Property((AggregateTable e) => e.FunctionTypes).HasConversion((ICollection<AggregateTableFunctionType> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<List<AggregateTableFunctionType>>(v), new ValueComparer<ICollection<AggregateTableFunctionType>>((ICollection<AggregateTableFunctionType> c1, ICollection<AggregateTableFunctionType> c2) => (c1 == null || c2 == null) ? false : c1.SequenceEqual(c2), (ICollection<AggregateTableFunctionType> c) => (c == null) ? 0 : c.Aggregate(0, (int a, AggregateTableFunctionType v) => HashCode.Combine(a, v.GetHashCode())), (ICollection<AggregateTableFunctionType> c) => (c == null) ? null : c.ToList()));
		modelBuilder.Entity<AggregateTable>().Property((AggregateTable e) => e.ExtendedHeaders).HasConversion((ICollection<string> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v), new ValueComparer<ICollection<string>>((ICollection<string> c1, ICollection<string> c2) => (c1 == null || c2 == null) ? false : c1.SequenceEqual(c2), (ICollection<string> c) => (c == null) ? 0 : c.Aggregate(0, (int a, string v) => HashCode.Combine(a, v.GetHashCode())), (ICollection<string> c) => (c == null) ? null : c.ToList()));
		modelBuilder.Entity<ScheduledTask>().Property((ScheduledTask e) => e.Trigger).HasConversion((ScheduledTrigger v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<ScheduledTrigger>(v), new ValueComparer<ScheduledTrigger>(favorStructuralComparisons: false));
		VariableCreating(modelBuilder);
		CreateAlarmTableInfo(modelBuilder);
		ConnectionCreating(modelBuilder);
		HistoricArchiveCreating(modelBuilder);
		InterconnectionCreating(modelBuilder);
		FormulaCreating(modelBuilder);
		DeviceStatsCreating(modelBuilder);
	}

	private static void CreateAlarmTableInfo(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Folder>().HasData(new Folder
		{
			Id = AlarmTableConst.AlarmFolderID,
			Name = "报警管理",
			ParentId = Guid.Empty,
			Level = 0,
			Sort = 1,
			CreateDateTime = DateTime.MinValue,
			OperationMode = SelectMode.None
		});
		modelBuilder.Entity<FilingTable>().HasData(new FilingTable
		{
			Id = AlarmTableConst.AlarmRealtimeTableID,
			FolderId = AlarmTableConst.AlarmFolderID,
			Name = "报警管理-实时表",
			Sort = 1,
			CreateDateTime = DateTime.MinValue,
			OperationMode = SelectMode.Include,
			FunctionMode = SelectMode.None,
			ExtendedHeaders = Array.Empty<string>(),
			OperationTypes = new List<OperationType>
			{
				OperationType.数据备份,
				OperationType.数据清除
			},
			Enable = true
		}, new FilingTable
		{
			Id = AlarmTableConst.AlarmHistoryTableID,
			FolderId = AlarmTableConst.AlarmFolderID,
			Name = "报警管理-历史表",
			Sort = 2,
			CreateDateTime = DateTime.MinValue,
			OperationMode = SelectMode.Include,
			FunctionMode = SelectMode.Include,
			FunctionTypes = new FilingTableFunctionType[1] { FilingTableFunctionType.储存设置 },
			ExtendedHeaders = Array.Empty<string>(),
			OperationTypes = new List<OperationType>
			{
				OperationType.数据备份,
				OperationType.数据清除
			},
			Enable = true
		});
		CreateAlarmRealtimeTableFieldInfo(modelBuilder);
		CreateAlarmHistoryTableFieldInfo(modelBuilder);
	}

	private static void CreateAlarmHistoryTableFieldInfo(ModelBuilder modelBuilder)
	{
		FilingTableField[] array = new FilingTableField[13]
		{
			new FilingTableField
			{
				Id = "27de6c1c038a4f16b09e9a009873eb17",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.报警点ID,
				FieldType = FieldType.文本,
				Sort = 1
			},
			new FilingTableField
			{
				Id = "966236b2a2da48a18a3a96d5e5d55dab",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.报警时间,
				FieldType = FieldType.日期
			},
			new FilingTableField
			{
				Id = "76e62fce15174e60b8e06a9a79652a9b",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.恢复时间,
				FieldType = FieldType.日期
			},
			new FilingTableField
			{
				Id = "09639397b29c48f2939d54cc78586602",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.持续时间,
				FieldType = FieldType.数值
			},
			new FilingTableField
			{
				Id = "b65474ecb79643deb187ee2d23cc4594",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.持续时间m,
				FieldType = FieldType.数值
			},
			new FilingTableField
			{
				Id = "91ec6006445d4f4f88be24de17fe90f4",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.持续时间h,
				FieldType = FieldType.数值
			},
			new FilingTableField
			{
				Id = "e98c74ea7e69423e88ee83c33e19c1b9",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.状态,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true
			},
			new FilingTableField
			{
				Id = "c669da55102f497fb9e1609099bf3c0d",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.报警组,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true
			},
			new FilingTableField
			{
				Id = "208c49d7d62a4a42b22e68960bfd3c7c",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.报警名称,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true
			},
			new FilingTableField
			{
				Id = "d574d458ff66474aa9b8502fa22810f1",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.报警信息,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true
			},
			new FilingTableField
			{
				Id = "3e1d35a7e78349699c2ef57938f71934",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.报警级别,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true
			},
			new FilingTableField
			{
				Id = "3b8d3551-9f37-45fd-becf-0213cfdfca09",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.报警值,
				FieldType = FieldType.文本
			},
			new FilingTableField
			{
				Id = "58c40706-ae46-4825-8609-cf8a0542b906",
				FilingTableId = AlarmTableConst.AlarmHistoryTableID,
				FieldName = AlarmTableConst.备注,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true
			}
		};
		int num = 0;
		FilingTableField[] array2 = array;
		foreach (FilingTableField obj in array2)
		{
			num = (obj.Sort = num + 1);
			obj.AssociatedVariable = string.Empty;
			obj.Formula = string.Empty;
		}
		modelBuilder.Entity<FilingTableField>().HasData(array);
	}

	private static void CreateAlarmRealtimeTableFieldInfo(ModelBuilder modelBuilder)
	{
		FilingTableField[] array = new FilingTableField[9]
		{
			new FilingTableField
			{
				Id = "104d20d18aec41cc9bb21066579f2e85",
				FilingTableId = AlarmTableConst.AlarmRealtimeTableID,
				FieldName = AlarmTableConst.报警点ID,
				FieldType = FieldType.文本,
				Sort = 1
			},
			new FilingTableField
			{
				Id = "9973cc1222f9437c8647ed66efe76179",
				FilingTableId = AlarmTableConst.AlarmRealtimeTableID,
				FieldName = AlarmTableConst.报警时间,
				FieldType = FieldType.日期,
				Sort = 1
			},
			new FilingTableField
			{
				Id = "e06e7965beab42d9af0e1ba49ef27ab2",
				FilingTableId = AlarmTableConst.AlarmRealtimeTableID,
				FieldName = AlarmTableConst.状态,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true,
				Sort = 1
			},
			new FilingTableField
			{
				Id = "d9b0aa5b7ca5487b973e50711ccb4d21",
				FilingTableId = AlarmTableConst.AlarmRealtimeTableID,
				FieldName = AlarmTableConst.报警组,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true,
				Sort = 1
			},
			new FilingTableField
			{
				Id = "638fc52f83d14f0f8076b223fa626cb5",
				FilingTableId = AlarmTableConst.AlarmRealtimeTableID,
				FieldName = AlarmTableConst.报警名称,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true,
				Sort = 1
			},
			new FilingTableField
			{
				Id = "8251c39bc1934b6b96e7fd82f315ba62",
				FilingTableId = AlarmTableConst.AlarmRealtimeTableID,
				FieldName = AlarmTableConst.报警信息,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true,
				Sort = 1
			},
			new FilingTableField
			{
				Id = "1fbcd14cf372416d8a637f65e7815042",
				FilingTableId = AlarmTableConst.AlarmRealtimeTableID,
				FieldName = AlarmTableConst.报警级别,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true,
				Sort = 1
			},
			new FilingTableField
			{
				Id = "1a40e517-dc04-4570-ac58-aa11e468bb13",
				FilingTableId = AlarmTableConst.AlarmRealtimeTableID,
				FieldName = AlarmTableConst.报警值,
				FieldType = FieldType.文本
			},
			new FilingTableField
			{
				Id = "182771ed-d5ea-4130-989b-6a915889afd5",
				FilingTableId = AlarmTableConst.AlarmRealtimeTableID,
				FieldName = AlarmTableConst.备注,
				FieldType = FieldType.文本,
				IsMultipleLanguage = true
			}
		};
		int num = 0;
		FilingTableField[] array2 = array;
		foreach (FilingTableField obj in array2)
		{
			num = (obj.Sort = num + 1);
			obj.AssociatedVariable = string.Empty;
			obj.Formula = string.Empty;
		}
		modelBuilder.Entity<FilingTableField>().HasData(array);
	}

	private static void VariableCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<VarTunnel>().Property((VarTunnel e) => e.Config).HasConversion((JsonElement? v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<JsonElement?>(v), new ValueComparer<JsonElement?>(favorStructuralComparisons: false));
		modelBuilder.Entity<VarTag>().Property((VarTag e) => e.Config).HasConversion((JsonElement? v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<JsonElement?>(v), new ValueComparer<JsonElement?>(favorStructuralComparisons: false));
		modelBuilder.Entity<VarTag>().Property((VarTag e) => e.DataTypeRefContent).HasConversion((VariableRefTypeContent v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<VariableRefTypeContent>(v), new ValueComparer<VariableRefTypeContent>(favorStructuralComparisons: false));
		modelBuilder.Entity<VarRefType>().Property((VarRefType e) => e.Conent).HasConversion((VariableRefTypeContent v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<VariableRefTypeContent>(v), new ValueComparer<VariableRefTypeContent>(favorStructuralComparisons: false));
		modelBuilder.Entity<VarRefTypeTemplate>().Property((VarRefTypeTemplate e) => e.Template).HasConversion((Dictionary<string, VariableInfo> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, VariableInfo>>(v), new ValueComparer<Dictionary<string, VariableInfo>>(favorStructuralComparisons: false));
		modelBuilder.Entity<VarHeartbeat>().Property((VarHeartbeat e) => e.Config).HasConversion((VarHeartbeatConfig[] v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<VarHeartbeatConfig[]>(v) ?? Array.Empty<VarHeartbeatConfig>(), new ValueComparer<VarHeartbeatConfig[]>(favorStructuralComparisons: false));
		modelBuilder.Entity<VarTag>().HasIndex((VarTag _) => _.TunnelId);
		modelBuilder.Entity<VarTag>().HasIndex((VarTag _) => _.GroupId);
		modelBuilder.Entity<VarTag>().HasIndex((VarTag _) => _.Name);
		modelBuilder.Entity<VarTag>().HasIndex((VarTag _) => new { _.TunnelId, _.Sort });
		modelBuilder.Entity<VarGroup>().HasIndex((VarGroup _) => _.TunnelId);
		modelBuilder.Entity<VarGroup>().HasIndex((VarGroup _) => _.Name);
		modelBuilder.Entity<VarTunnel>().HasIndex((VarTunnel _) => _.ParentId);
		modelBuilder.Entity<VarTunnel>().HasData(new VarTunnel
		{
			Id = 1,
			Sort = 0,
			Name = "系统变量",
			Type = VariableType.System,
			Enable = true
		});
		int sort = 1;
		modelBuilder.Entity<VarTag>().HasData(VariableConsts.SystemTags.Select((VariableInfo x) => new VarTag
		{
			Id = x.Id,
			GroupId = null,
			TunnelId = 1,
			Sort = sort++,
			Name = x.Name,
			Type = x.Type,
			Config = x.Config,
			DataType = x.DataType,
			ScopeType = x.ScopeType,
			Description = x.Description
		}));
	}

	private static void ConnectionCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<ConnectionItem>().Property((ConnectionItem e) => e.Password).HasConversion((string v) => AesHelper.AESEncrypt(v ?? string.Empty), (byte[] v) => AesHelper.AESDecrypt(v), new ValueComparer<string>(favorStructuralComparisons: false));
		modelBuilder.Entity<TableItem>().Property((TableItem e) => e.Fields).HasConversion((ICollection<TableItemField> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<List<TableItemField>>(v), new ValueComparer<ICollection<TableItemField>>(favorStructuralComparisons: false));
		modelBuilder.Entity<TableItem>().Property((TableItem e) => e.Detail).HasConversion((TableItemDetail v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<TableItemDetail>(v), new ValueComparer<TableItemDetail>(favorStructuralComparisons: false));
		modelBuilder.Entity<TableItem>().Property((TableItem e) => e.Action).HasConversion((TableItemAction v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<TableItemAction>(v), new ValueComparer<TableItemAction>(favorStructuralComparisons: false));
		modelBuilder.Entity<TableItemTrigger>().Property((TableItemTrigger e) => e.AlarmPointIds).HasConversion((ICollection<Guid> v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<List<Guid>>(v), new ValueComparer<ICollection<Guid>>((ICollection<Guid> c1, ICollection<Guid> c2) => (c1 == null || c2 == null) ? false : c1.SequenceEqual(c2), (ICollection<Guid> c) => (c == null) ? 0 : c.Aggregate(0, (int a, Guid v) => HashCode.Combine(a, ((object)v).GetHashCode())), (ICollection<Guid> c) => (c == null) ? null : c.ToList()));
		modelBuilder.Ignore<PeripheralForceRequest>();
	}

	private static void HistoricArchiveCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<HistoricGroup>().Property((HistoricGroup e) => e.ArchiveSetting).HasConversion((ArchiveSetting v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<ArchiveSetting>(v), new ValueComparer<ArchiveSetting>(favorStructuralComparisons: false));
		modelBuilder.Entity<HistoricGroup>().Property((HistoricGroup e) => e.StorageSetting).HasConversion((StorageSetting v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<StorageSetting>(v), new ValueComparer<StorageSetting>(favorStructuralComparisons: false));
		modelBuilder.Entity<VarArchiveMapping>().HasIndex((VarArchiveMapping _) => new { _.VarId }).IsUnique();
		modelBuilder.Entity<VarArchiveMapping>().HasIndex((VarArchiveMapping _) => new { _.HistoricGroupId });
		modelBuilder.Entity<VarArchiveMapping>().Property((VarArchiveMapping e) => e.ArchiveSetting).HasConversion((ArchiveSetting v) => System.Text.Json.JsonSerializer.Serialize(v), (string v) => System.Text.Json.JsonSerializer.Deserialize<ArchiveSetting>(v), new ValueComparer<ArchiveSetting>(favorStructuralComparisons: false));
	}

	private static void InterconnectionCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<ApiConfig>().Property((ApiConfig e) => e.Method).HasConversion((HttpMethod v) => v.ToString(), (string v) => Enum.Parse<HttpMethod>(v));
		modelBuilder.Entity<GlobalParameter>().Property((GlobalParameter e) => e.Position).HasConversion((ParameterPosition v) => v.ToString(), (string v) => Enum.Parse<ParameterPosition>(v));
		modelBuilder.Entity<ApiParameter>().Property((ApiParameter e) => e.Position).HasConversion((ParameterPosition v) => v.ToString(), (string v) => Enum.Parse<ParameterPosition>(v));
	}

	private static void FormulaCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Formula>().Property((Formula e) => e.DynamicFields).HasConversion((List<FormulaDynamicFieldModel> v) => JsonConvert.SerializeObject(v), (string v) => JsonConvert.DeserializeObject<List<FormulaDynamicFieldModel>>(v), new ValueComparer<List<FormulaDynamicFieldModel>>(favorStructuralComparisons: false));
		Guid guid = Guid.Parse("d42d7a4e-a5fd-4479-b3de-780a106dad18");
		modelBuilder.Entity<Folder>().HasData(new Folder
		{
			Id = guid,
			Name = "配方管理",
			ParentId = Guid.Empty,
			Level = 0,
			Sort = 3,
			CreateDateTime = DateTime.MinValue,
			OperationMode = SelectMode.None
		});
		Guid guid2 = Guid.Parse("ce2a46c6-0432-4697-9ed9-fac28493c28c");
		modelBuilder.Entity<FilingTable>().HasData(new FilingTable
		{
			Id = guid2,
			FolderId = guid,
			Name = "配方记录",
			Sort = 0,
			CreateDateTime = DateTime.MinValue,
			OperationMode = SelectMode.Include,
			FunctionMode = SelectMode.None,
			FunctionTypes = new FilingTableFunctionType[1] { FilingTableFunctionType.储存设置 },
			ExtendedHeaders = Array.Empty<string>(),
			OperationTypes = new List<OperationType> { OperationType.数据备份 },
			Enable = true
		});
		FilingTableField[] data = new FilingTableField[5]
		{
			new FilingTableField
			{
				Id = "8c925d1d-ce03-4f3d-b132-4b329f6de54a",
				FilingTableId = guid2,
				FieldName = "配方集名称",
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = 1
			},
			new FilingTableField
			{
				Id = "9f1de9db-3586-4d8b-97a9-51f076ff6097",
				FilingTableId = guid2,
				FieldName = "配方集描述",
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = 2
			},
			new FilingTableField
			{
				Id = "1e8bbfb8-3d3b-4e03-9fc3-f543dee6f083",
				FilingTableId = guid2,
				FieldName = "配方名称",
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = 3
			},
			new FilingTableField
			{
				Id = "ebb7940c-185f-4965-9a0e-3ad52e017a5d",
				FilingTableId = guid2,
				FieldName = "使用状态",
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = 4
			},
			new FilingTableField
			{
				Id = "44a1683f-656f-4ac8-a221-0874784f132a",
				FilingTableId = guid2,
				FieldName = "配方ID",
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = 5
			}
		};
		modelBuilder.Entity<FilingTableField>().HasData(data);
	}

	private static void DeviceStatsCreating(ModelBuilder modelBuilder)
	{
		DateTime dateTime = new DateTime(2024, 11, 27, 18, 50, 39, 363, DateTimeKind.Local).AddTicks(9653L);
		modelBuilder.Entity<DeviceStatsSetting>().HasData(new DeviceStatsSetting
		{
			Id = Guid.Parse("19d5030d-342c-4910-b29f-261585ee7c98"),
			State = true,
			Oee = true,
			RealTimeRange = "1",
			DataClear = "true",
			StateVariableType = StateVariableType.Boolean,
			CreationTime = dateTime,
			UpdateTime = dateTime
		});
		modelBuilder.Entity<DeviceState>().HasData(new DeviceState
		{
			Id = Guid.Parse("dd7ffbe6-e29b-4954-b00f-27810208641a"),
			SystemName = "停机",
			StateName = "停机",
			SortOrder = 0,
			Systematic = true,
			CreationTime = dateTime,
			UpdateTime = dateTime
		}, new DeviceState
		{
			Id = Guid.Parse("501aeb8b-189d-4a2f-b11b-216235b2bb99"),
			SystemName = "运行",
			StateName = "运行",
			SortOrder = 1,
			Systematic = true,
			CreationTime = dateTime,
			UpdateTime = dateTime
		}, new DeviceState
		{
			Id = Guid.Parse("0362460d-3ae4-45d5-99f3-3209d919a901"),
			SystemName = "故障",
			StateName = "报警",
			SortOrder = 2,
			Systematic = true,
			CreationTime = dateTime,
			UpdateTime = dateTime
		});
		modelBuilder.Entity<Folder>().HasData(new Folder
		{
			Id = DataConsts.FolderId,
			Name = "设备运行统计",
			ParentId = Guid.Empty,
			Level = 0,
			Sort = 5,
			CreateDateTime = DateTime.MinValue,
			OperationMode = SelectMode.None
		});
		modelBuilder.Entity<FilingTable>().HasData(CreateFilingTable(DataConsts.TablePeriodBaseId, DataConsts.FolderId, "状态时长记录", 1), CreateFilingTable(DataConsts.TableOeeBaseId, DataConsts.FolderId, "OEE记录", 2), CreateFilingTable(DataConsts.TablePeriodShiftId, DataConsts.FolderId, "状态时长班次日统计", 3), CreateFilingTable(DataConsts.TableOeeShiftId, DataConsts.FolderId, "OEE班次日统计", 4), CreateFilingTable(DataConsts.TableOeeDateId, DataConsts.FolderId, "OEE日统计", 5));
		List<FilingTableField> data = new List<FilingTableField>
		{
			CreateFilingField(DataConsts.TablePeriodBaseId, "a9243e3c-d015-4fb7-a8a6-fccd1e4cb1b1", "设备名称", FieldType.文本, 1, isMultipleLanguage: true),
			CreateFilingField(DataConsts.TablePeriodBaseId, "4d16aa1c-67c3-4a24-9c48-b42f221ac3e7", "开始时间", FieldType.日期, 2),
			CreateFilingField(DataConsts.TablePeriodBaseId, "6fa9b2ec-b40a-4cd9-8b6c-49ae79cecdb7", "结束时间", FieldType.日期, 3),
			CreateFilingField(DataConsts.TablePeriodBaseId, "6aa556fb-fd14-469d-b0c6-029052ae64c2", "累计时长(min)", FieldType.数值, 4),
			CreateFilingField(DataConsts.TablePeriodBaseId, "0721b13a-cce9-4fe1-9c6e-2ea4be6a9402", "设备状态", FieldType.文本, 5, isMultipleLanguage: true),
			CreateFilingField(DataConsts.TablePeriodBaseId, "bb8d4bd1-efcc-44b7-a343-cdd9d710867e", "班次", FieldType.文本, 6, isMultipleLanguage: true),
			CreateFilingField(DataConsts.TablePeriodBaseId, "a9c7941d-8138-4bc9-949d-2b4c185aabfb", "班次日期", FieldType.日期, 7)
		};
		modelBuilder.Entity<FilingTableField>().HasData(data);
		List<FilingTableField> data2 = new List<FilingTableField>
		{
			CreateFilingField(DataConsts.TableOeeBaseId, "4966d4f2-827a-41cd-b8cb-82001f1816d1", "设备名称", FieldType.文本, 1, isMultipleLanguage: true),
			CreateFilingField(DataConsts.TableOeeBaseId, "0cdd20f5-b452-4f7c-aef7-c241ad27556e", "统计时间", FieldType.日期, 2),
			CreateFilingField(DataConsts.TableOeeBaseId, "85463d49-3110-40f2-99cb-c95eadee74b9", "产量", FieldType.数值, 3),
			CreateFilingField(DataConsts.TableOeeBaseId, "c38b6378-3ae1-4a7c-8e51-27bb43c306c6", "良品数", FieldType.数值, 4),
			CreateFilingField(DataConsts.TableOeeBaseId, "e74f3767-3e31-4275-82dd-119bdc2d706d", "不良数", FieldType.数值, 5),
			CreateFilingField(DataConsts.TableOeeBaseId, "14771083-fb8a-4f49-990c-7b9b218da7c9", "实际运行时间(min)", FieldType.数值, 6),
			CreateFilingField(DataConsts.TableOeeBaseId, "ec04279b-bea2-4684-9f9b-63045cc8127f", "班次", FieldType.文本, 7, isMultipleLanguage: true),
			CreateFilingField(DataConsts.TableOeeBaseId, "86cae794-ee7c-4d1b-965c-0a36c1ab242a", "班次日期", FieldType.日期, 8)
		};
		modelBuilder.Entity<FilingTableField>().HasData(data2);
		List<FilingTableField> data3 = new List<FilingTableField>
		{
			CreateFilingField(DataConsts.TablePeriodShiftId, "b7d99185-9532-436d-9fa9-47953017881e", "设备名称", FieldType.文本, 1, isMultipleLanguage: true),
			CreateFilingField(DataConsts.TablePeriodShiftId, "23a1d821-c6c1-4c97-ae6c-538269be1414", "统计时间", FieldType.日期, 2),
			CreateFilingField(DataConsts.TablePeriodShiftId, "13572294-d8f9-474d-9479-d2c7e8c0fa8a", "累计时长(min)", FieldType.数值, 3),
			CreateFilingField(DataConsts.TablePeriodShiftId, "d65d3f41-e8f4-4154-82e3-360c8834f493", "设备状态", FieldType.文本, 4, isMultipleLanguage: true),
			CreateFilingField(DataConsts.TablePeriodShiftId, "391646b6-1924-4504-ae86-776a4b4ee661", "班次", FieldType.文本, 5, isMultipleLanguage: true),
			CreateFilingField(DataConsts.TablePeriodShiftId, "5f39d3e4-229c-4455-aeae-f0e1ef6c782f", "班次日期", FieldType.日期, 6)
		};
		modelBuilder.Entity<FilingTableField>().HasData(data3);
		List<FilingTableField> data4 = new List<FilingTableField>
		{
			CreateFilingField(DataConsts.TableOeeShiftId, "70228423-222c-42d1-9c0b-1da4e8aa6834", "设备名称", FieldType.文本, 1, isMultipleLanguage: true),
			CreateFilingField(DataConsts.TableOeeShiftId, "e74c75df-e4d0-4dcf-9bb7-506a17ac4b4d", "统计时间", FieldType.日期, 2),
			CreateFilingField(DataConsts.TableOeeShiftId, "86b03292-ce58-4c9a-8b40-6102f1b74714", "产量", FieldType.数值, 3),
			CreateFilingField(DataConsts.TableOeeShiftId, "4f73e6ac-93a5-4140-a5a9-8ac60d0c62e3", "良品数", FieldType.数值, 4),
			CreateFilingField(DataConsts.TableOeeShiftId, "6e8081fa-dba7-4058-b77a-05e2406dd468", "不良数", FieldType.数值, 5),
			CreateFilingField(DataConsts.TableOeeShiftId, "b4ec20e8-24d0-4176-8202-2b21050286f3", "实际运行时间(min)", FieldType.数值, 6),
			CreateFilingField(DataConsts.TableOeeShiftId, "bb0c2906-c9d8-4589-9501-b6c2d7ab377b", "计划运行时间(min)", FieldType.数值, 7),
			CreateFilingField(DataConsts.TableOeeShiftId, "67904b30-f2b3-4bc7-b154-f8e3972f82ad", "计划产量", FieldType.数值, 8),
			CreateFilingField(DataConsts.TableOeeShiftId, "4987c15a-be3f-47a1-b935-32dfa52ca1e5", "理论产量", FieldType.数值, 9),
			CreateFilingField(DataConsts.TableOeeShiftId, "bf60820b-0856-48fa-9001-7424170016c6", "班次", FieldType.文本, 10, isMultipleLanguage: true),
			CreateFilingField(DataConsts.TableOeeShiftId, "0a3716b4-3f10-45b3-ba59-d818636a4e8e", "班次日期", FieldType.日期, 11),
			CreateFilingField(DataConsts.TableOeeShiftId, "584b0d6a-0e69-47e5-b6b2-1acddc85f72d", "时间利用率", FieldType.数值, 12),
			CreateFilingField(DataConsts.TableOeeShiftId, "3d8295dc-7b0f-4039-814d-b3c739d29720", "性能利用率", FieldType.数值, 13),
			CreateFilingField(DataConsts.TableOeeShiftId, "b6fafb9e-a203-48e4-b211-350e064d2dfd", "合格率", FieldType.数值, 14),
			CreateFilingField(DataConsts.TableOeeShiftId, "370c9064-b91f-4ee5-a851-64c4a97e1773", "OEE", FieldType.数值, 15),
			CreateFilingField(DataConsts.TableOeeShiftId, "235213a8-1266-4c41-805b-02670e41c9e3", "达成率", FieldType.数值, 16)
		};
		modelBuilder.Entity<FilingTableField>().HasData(data4);
		List<FilingTableField> data5 = new List<FilingTableField>
		{
			CreateFilingField(DataConsts.TableOeeDateId, "30826287-de22-44ef-a497-dd000872130d", "设备名称", FieldType.文本, 1, isMultipleLanguage: true),
			CreateFilingField(DataConsts.TableOeeDateId, "29ded2e2-6874-4860-8291-4c11739b5bf1", "统计时间", FieldType.日期, 2),
			CreateFilingField(DataConsts.TableOeeDateId, "21663406-c939-4fa8-b9f3-749866768d85", "产量", FieldType.数值, 3),
			CreateFilingField(DataConsts.TableOeeDateId, "da46b409-8ea9-48c9-842f-0a3805a6f927", "良品数", FieldType.数值, 4),
			CreateFilingField(DataConsts.TableOeeDateId, "4ed3e3ab-8dd5-42ef-a186-c2ea4bfcc1f4", "不良数", FieldType.数值, 5),
			CreateFilingField(DataConsts.TableOeeDateId, "0d0551e1-c8eb-45f9-921b-631254e96c76", "实际运行时间(min)", FieldType.数值, 6),
			CreateFilingField(DataConsts.TableOeeDateId, "7e06c543-2e79-417e-a921-a4fd5df4cfe6", "计划运行时间(min)", FieldType.数值, 7),
			CreateFilingField(DataConsts.TableOeeDateId, "f9599fc8-a9a5-4db9-b7c3-0ede7a1e29f2", "计划产量", FieldType.数值, 8),
			CreateFilingField(DataConsts.TableOeeDateId, "36cb9a8a-efd0-4c34-affc-a82e6038ff4c", "理论产量", FieldType.数值, 9),
			CreateFilingField(DataConsts.TableOeeDateId, "60392bbd-01b8-4972-a886-9c16bcee13b4", "班次日期", FieldType.日期, 10),
			CreateFilingField(DataConsts.TableOeeDateId, "636a17ba-21fc-41d5-82f0-2301cfa57e9a", "时间利用率", FieldType.数值, 11),
			CreateFilingField(DataConsts.TableOeeDateId, "b2009f4a-722b-42b3-8c16-6677136b5cf3", "性能利用率", FieldType.数值, 12),
			CreateFilingField(DataConsts.TableOeeDateId, "673475aa-b717-4d99-a0df-f6c9a51acece", "合格率", FieldType.数值, 13),
			CreateFilingField(DataConsts.TableOeeDateId, "8647708a-78a0-42f1-9b3d-331eeffcf7d8", "OEE", FieldType.数值, 14),
			CreateFilingField(DataConsts.TableOeeDateId, "122ba91f-974d-4ce6-ae3e-c07ef8c66a16", "达成率", FieldType.数值, 15)
		};
		modelBuilder.Entity<FilingTableField>().HasData(data5);
	}

	private static FilingTableField CreateFilingField(Guid tableId, string id, string name, FieldType fieldType, int sort, bool isMultipleLanguage = false)
	{
		return new FilingTableField
		{
			Id = id,
			FilingTableId = tableId,
			FieldName = name,
			FieldType = fieldType,
			AssociatedVariable = string.Empty,
			Formula = string.Empty,
			IsMultipleLanguage = isMultipleLanguage,
			Sort = sort
		};
	}

	private static FilingTable CreateFilingTable(Guid id, Guid folderId, string name, int sort, ICollection<FilingTableFunctionType>? functionTypes = null, ICollection<OperationType>? operationTypes = null, SelectMode operationMode = SelectMode.Include, SelectMode functionMode = SelectMode.Include, ICollection<string>? extendedHeaders = null, DateTime? createDateTime = null, bool enable = true)
	{
		FilingTable filingTable = new FilingTable();
		filingTable.Id = id;
		filingTable.FolderId = folderId;
		filingTable.Name = name;
		filingTable.Sort = sort;
		filingTable.CreateDateTime = createDateTime ?? DateTime.MinValue;
		filingTable.OperationMode = operationMode;
		filingTable.FunctionMode = functionMode;
		filingTable.FunctionTypes = functionTypes ?? new FilingTableFunctionType[1] { FilingTableFunctionType.储存设置 };
		filingTable.ExtendedHeaders = extendedHeaders ?? Array.Empty<string>();
		filingTable.OperationTypes = operationTypes ?? new OperationType[2]
		{
			OperationType.数据备份,
			OperationType.数据清除
		};
		filingTable.Enable = enable;
		return filingTable;
	}

	public async Task MigrateConfigDataAsync(string[] newMigrations)
	{
		if (Enumerable.Contains(newMigrations, "20240328133012_2.10.0-beta.20240328"))
		{
			await MigrateGenerateIntervals();
		}
		if (Enumerable.Contains(newMigrations, "20240821011314_2.17.1-beta.20240821"))
		{
			await MigrateLanguageCode();
		}
		if (Enumerable.Contains(newMigrations, "20250818105811_2.34.0-beta.20250818"))
		{
			await MigratePermissionMode();
		}
	}

	private async Task MigrateGenerateIntervals()
	{
		int[] defaultIntervals = new int[3] { 100, 500, 1000 };
		IEnumerable<VarTunnel> enumerable = (await VarTunnels.Where((VarTunnel x) => (int)x.Type == 1).ToListAsync()).Where((VarTunnel x) => x.IsEndTunnel());
		foreach (VarTunnel tunnel in enumerable)
		{
			List<int> list = (from x in await VarTags.Where((VarTag x) => x.TunnelId == tunnel.Id && x.Config.HasValue).ToListAsync()
				select x.Config.Value.GetProperty("interval").GetInt32() into x
				group x by x into x
				select x.Key).ToList();
			if (list.Count < 3)
			{
				List<int> list2 = defaultIntervals.Except(list).ToList();
				int count = list.Count;
				for (int num = 0; num < 3 - count; num++)
				{
					list.Add(list2[num]);
				}
			}
			int num2 = 0;
			List<VarInterval> list3 = new List<VarInterval>();
			foreach (int item in list)
			{
				list3.Add(new VarInterval
				{
					Interval = item,
					TunnelId = tunnel.Id,
					Enable = true,
					CreateTime = DateTime.Now,
					UpdateTime = DateTime.Now,
					Sort = num2++
				});
			}
			await VarIntervals.AddRangeAsync(list3);
		}
		await SaveChangesAsync();
	}

	private async Task MigrateLanguageCode()
	{
		Dictionary<string, string> oldLanguageCodeReplaceDic = new Dictionary<string, string>
		{
			{ "zh-CN", "zh-Hans" },
			{ "en-US", "en" },
			{ "id-ID", "id" },
			{ "th-TH", "th" }
		};
		foreach (LanguageList item in await LanguageLists.ToListAsync())
		{
			if (oldLanguageCodeReplaceDic.ContainsKey(item.LanguageType))
			{
				CultureInfo cultureInfo = CultureInfo.GetCultureInfo(oldLanguageCodeReplaceDic[item.LanguageType]);
				item.LanguageType = oldLanguageCodeReplaceDic[item.LanguageType];
				item.Name = cultureInfo.DisplayName;
				LanguageLists.Update(item);
			}
		}
		await SaveChangesAsync();
	}

	private async Task MigratePermissionMode()
	{
		ViewSettings entity = new ViewSettings
		{
			Key = "permissionMode",
			Value = 1.ToString(),
			CreateTime = DateTime.Now,
			UpdateTime = DateTime.Now
		};
		ViewSettings.Add(entity);
		await SaveChangesAsync();
	}
}
