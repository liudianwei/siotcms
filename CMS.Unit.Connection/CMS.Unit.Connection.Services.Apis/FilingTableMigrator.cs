using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.DataPersistence.Data;
using CMS.Framework.DataPipline.Models;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Project.Annotions;
using CMS.Unit.Connection.Models.Consts.Apis;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.Apis;

[ProductMigrator]
public class FilingTableMigrator : IProjectRuntimeMigrator
{
	private IProjectAccessor _projectAccessor;

	private IDataRuntimeConfig _dataRuntimeConfig;

	private ILogger<FilingTableMigrator> _logger;

	private IFilingTableService _filingTableService;

	private IFilingTableRepository _filingTableRepository;

	private IFolderRepository _folderRepository;

	private IFolderService _folderService;

	private IEnumerable<IDataMigrationProvider> _providers;

	public async Task UpgradeAsync(CMS.Project.Project project, IServiceProvider serviceProvider)
	{
		_projectAccessor = serviceProvider.GetRequiredService<IProjectAccessor>();
		_dataRuntimeConfig = serviceProvider.GetRequiredService<IDataRuntimeConfig>();
		_logger = serviceProvider.GetRequiredService<ILogger<FilingTableMigrator>>();
		_filingTableService = serviceProvider.GetRequiredService<IFilingTableService>();
		_filingTableRepository = serviceProvider.GetRequiredService<IFilingTableRepository>();
		_folderRepository = serviceProvider.GetRequiredService<IFolderRepository>();
		_folderService = serviceProvider.GetRequiredService<IFolderService>();
		_providers = serviceProvider.GetRequiredService<IEnumerable<IDataMigrationProvider>>();
		await Migration().ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task Migration()
	{
		if ((await _folderService.GetFoldersAsync().ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault((Folder p) => p.Id == InterconnectionConst.InterconnectionFolderID) == null)
		{
			await MigrationFolder().ConfigureAwait(continueOnCapturedContext: false);
		}
		if ((await _filingTableService.GetFilingTablesAsync().ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault((FilingTable p) => p.Id == InterconnectionConst.InterconnectionAPICallLogTableID) == null)
		{
			await MigrationTable().ConfigureAwait(continueOnCapturedContext: false);
			await SetSetStorageConfig().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task SetSetStorageConfig()
	{
		if (await _filingTableService.GetFilingTableAsync(InterconnectionConst.InterconnectionAPICallLogTableID).ConfigureAwait(continueOnCapturedContext: false) != null)
		{
			await _filingTableService.SetFilingTableStorageConfigAsync(InterconnectionConst.InterconnectionAPICallLogTableID, enableClear: true, 7, TimeUnit.日, backupBeforeClear: false, null).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task MigrationFolder()
	{
		if ((await _folderRepository.GetAllAsync().ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault((Folder p) => p.Id == InterconnectionConst.InterconnectionFolderID) == null)
		{
			await _folderRepository.AddAsync(new Folder
			{
				Id = InterconnectionConst.InterconnectionFolderID,
				Name = "数据互联",
				Level = 0,
				ParentId = Guid.Empty,
				CreateDateTime = DateTime.Now,
				OperationMode = SelectMode.None,
				Sort = 1
			}).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task MigrationTable()
	{
		List<TableStructure> list = new List<TableStructure>
		{
			new TableStructure
			{
				TableName = "API接口调用日志",
				TableID = InterconnectionConst.InterconnectionAPICallLogTableID,
				FolderID = InterconnectionConst.InterconnectionFolderID,
				TableColumns = new List<TableStructure.TableColumn>
				{
					new TableStructure.TableColumn
					{
						ColumnName = "服务ID"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "服务名称"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "接口ID"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "接口名称"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "错误消息"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "请求时间",
						FieldType = FieldType.日期
					},
					new TableStructure.TableColumn
					{
						ColumnName = "请求方法"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "请求地址"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "请求Headers"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "请求ContentType"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "请求Body"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "响应时间",
						FieldType = FieldType.日期
					},
					new TableStructure.TableColumn
					{
						ColumnName = "耗时",
						FieldType = FieldType.数值
					},
					new TableStructure.TableColumn
					{
						ColumnName = "是否网络错误"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "响应状态码",
						FieldType = FieldType.数值
					},
					new TableStructure.TableColumn
					{
						ColumnName = "响应Headers"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "响应ContentType"
					},
					new TableStructure.TableColumn
					{
						ColumnName = "响应Body"
					}
				}
			}
		};
		foreach (TableStructure item in list)
		{
			await MigrationTable(_filingTableService, _filingTableRepository, item).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task MigrationTable(IFilingTableService filingTableService, IFilingTableRepository filingTableRepository, TableStructure tableStructure)
	{
		FilingTable table = await filingTableService.GetFilingTableAsync(tableStructure.TableID).ConfigureAwait(continueOnCapturedContext: false);
		if (table == null)
		{
			table = await filingTableService.AddFilingTableAsync(tableStructure.FolderID, tableStructure.TableName, 1, (FilingTable filingTable) =>
			{
				filingTable.Id = tableStructure.TableID;
				filingTable.CreateDateTime = DateTime.MinValue;
				filingTable.OperationMode = SelectMode.Include;
				filingTable.FunctionMode = SelectMode.Include;
				filingTable.FunctionTypes = new FilingTableFunctionType[1] { FilingTableFunctionType.储存设置 };
				filingTable.ExtendedHeaders = Array.Empty<string>();
				filingTable.OperationTypes = new List<OperationType> { OperationType.数据清除 };
				filingTable.Enable = true;
			}).ConfigureAwait(continueOnCapturedContext: false);
		}
		List<FilingTableField> oldTableFields = await filingTableService.GetFilingTableFieldsAsync(table.Id, queryHeader: false).ConfigureAwait(continueOnCapturedContext: false);
		List<FilingTableField> newTableFields = tableStructure.TableColumns.Select((TableStructure.TableColumn p) =>
		{
			FilingTableField filingTableField = oldTableFields.FirstOrDefault((FilingTableField o) => o.FieldName == p.ColumnName);
			return new FilingTableField
			{
				Id = ((filingTableField == null) ? FilingTableField.GeneId() : filingTableField.Id),
				FilingTableId = table.Id,
				FieldName = p.ColumnName,
				FieldType = p.FieldType,
				Sort = 1
			};
		}).ToList();
		int num = 0;
		foreach (FilingTableField item in newTableFields)
		{
			num = (item.Sort = num + 1);
			item.AssociatedVariable = string.Empty;
			item.Formula = string.Empty;
		}
		await filingTableRepository.DeleleFilingTableFieldsAsync(oldTableFields.Where((FilingTableField p) => !string.IsNullOrWhiteSpace(p.Id)).ToList()).ConfigureAwait(continueOnCapturedContext: false);
		await filingTableRepository.AddFilingTableFieldsAsync(newTableFields.Where((FilingTableField p) => !string.IsNullOrWhiteSpace(p.Id)).ToList()).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await DataMigratorHelper.RunMigratorAsync(_projectAccessor, _dataRuntimeConfig.GetCurrentProvider(), tableStructure.TableID.ToString(), newTableFields.Select((FilingTableField x) => DataMigratorHelper.ConvertToMig(x, _providers, tableStructure.TableID.ToString())).Concat(new MigrateFillingField[1] { DataMigratorHelper.ModelTimeField(_providers, tableStructure.TableID.ToString()) }), oldTableFields.Select((FilingTableField x) => DataMigratorHelper.ConvertToMig(x, _providers, tableStructure.TableID.ToString())).Concat(new MigrateFillingField[1] { DataMigratorHelper.ModelTimeField(_providers, tableStructure.TableID.ToString()) }), _logger).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			_logger.LogError("迁移接口互联业务归档表发生异常，TableName：" + tableStructure.TableName, ex);
		}
	}
}
