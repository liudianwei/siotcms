using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.DataPersistence.Data;
using CMS.Project.Abstractions;
using CMS.RuntimeDb.Models.Entities.Formulas;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Unit.Formula.Abstractions.IServices;
using CMS.Unit.Formula.Models.Entities;
using CMS.Unit.Formula.Models.Entities.Projects;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CMS.Unit.Formula.Services;

public class DataFormulaService : IDataFormulaService
{
	private readonly ConfigDbContext _configDbContext;

	private readonly IFilingTableService _filingTableService;

	private readonly IFilingTableRepository _filingTableRepository;

	private readonly ILogger<DataFormulaService> _logger;

	private readonly IProjectAccessor _projectAccessor;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	public DataFormulaService(ConfigDbContext configDbContext, IFilingTableService filingTableService, IFilingTableRepository filingTableRepository, ILogger<DataFormulaService> logger, IProjectAccessor projectAccessor, IDataRuntimeConfig dataRuntimeConfig)
	{
		_configDbContext = configDbContext;
		_filingTableService = filingTableService;
		_filingTableRepository = filingTableRepository;
		_logger = logger;
		_projectAccessor = projectAccessor;
		_dataRuntimeConfig = dataRuntimeConfig;
	}

	public async Task CreateAsync(RuntimeFormula formula)
	{
		FormulaSet formulaSet = await _configDbContext.FormulaSets.FirstOrDefaultAsync((FormulaSet x) => x.Id == formula.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
		if (formulaSet != null)
		{
			await CreateAsync(formula, formulaSet).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public async Task CreateManyAsync(IEnumerable<RuntimeFormula> formulas, bool hasMainData = false)
	{
		List<RuntimeFormula> formulaList = formulas.ToList();
		List<string> setIds = formulaList.Select((RuntimeFormula a) => a.FormulaSetId).Distinct().ToList();
		List<FormulaSet> sets = await _configDbContext.FormulaSets.Where((FormulaSet a) => setIds.Contains(a.Id)).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		foreach (RuntimeFormula formula in formulaList)
		{
			FormulaSet formulaSet = sets.FirstOrDefault((FormulaSet a) => a.Id == formula.FormulaSetId);
			if (formulaSet != null)
			{
				await CreateAsync(formula, formulaSet, hasMainData).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	public async Task UpdateAsync(RuntimeFormula formula)
	{
		List<(string FieldName, string Operator, object? Value)> conditions = new List<(string, string, object)> { ("配方ID", "=", formula.Id.ToString()) };
		Dictionary<string, object?> data = new Dictionary<string, object> { { "配方名称", formula.Name } };
		await _filingTableService.DataUpdateAsync(Guid.Parse("ce2a46c6-0432-4697-9ed9-fac28493c28c"), conditions, data).ConfigureAwait(continueOnCapturedContext: false);
		FormulaSet formulaSet = await _configDbContext.FormulaSets.FirstOrDefaultAsync((FormulaSet x) => x.Id == formula.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
		if (formulaSet == null || !formulaSet.IsCreateParameterTable)
		{
			return;
		}
		List<FormulaDynamicFieldModel> dynamicFields = JsonConvert.DeserializeObject<List<FormulaDynamicFieldModel>>(formula.DynamicFields);
		foreach (FormulaIngredient item in await _configDbContext.FormulaIngredients.Where((FormulaIngredient a) => a.FormulaSetId == formulaSet.Id).ToListAsync().ConfigureAwait(continueOnCapturedContext: false))
		{
			data.Add(item.Name, GetIngredientValue(dynamicFields, item.Id));
		}
		await _filingTableService.DataUpdateAsync(Guid.Parse(formulaSet.Id), conditions, data).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task UpdateManyAsync(FormulaSet formulaSet, string oldSetName)
	{
		List<(string FieldName, string Operator, object? Value)> conditions = new List<(string, string, object)> { ("配方集名称", "=", oldSetName) };
		Dictionary<string, object?> data = new Dictionary<string, object>
		{
			{ "配方集名称", formulaSet.Name },
			{ "配方集描述", formulaSet.Remark }
		};
		await _filingTableService.DataUpdateAsync(Guid.Parse("ce2a46c6-0432-4697-9ed9-fac28493c28c"), conditions, data).ConfigureAwait(continueOnCapturedContext: false);
		if (formulaSet.IsCreateParameterTable)
		{
			await _filingTableService.DataUpdateAsync(Guid.Parse(formulaSet.Id), conditions, data).ConfigureAwait(continueOnCapturedContext: false);
			string name = "配方参数-" + formulaSet.Name;
			await _filingTableService.RenameFilingTableAsync(Guid.Parse(formulaSet.Id), name).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public async Task UpdateUseStatusAsync(TagValueChanged change)
	{
		await ResetOldUse(change.Old).ConfigureAwait(continueOnCapturedContext: false);
		await SetNewUse(change.New).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task UpdateUseStatusAsync(string applyFormulaValue)
	{
		await SetNewUseStatus(applyFormulaValue).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task DeleteAsync(RuntimeFormula formula)
	{
		List<(string FieldName, string Operator, object? Value)> conditions = new List<(string, string, object)> { ("配方ID", "=", formula.Id.ToString()) };
		await _filingTableService.DataDeleteAsync(Guid.Parse("ce2a46c6-0432-4697-9ed9-fac28493c28c"), conditions).ConfigureAwait(continueOnCapturedContext: false);
		FormulaSet formulaSet = await _configDbContext.FormulaSets.FirstOrDefaultAsync((FormulaSet x) => x.Id == formula.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
		if (formulaSet != null && formulaSet.IsCreateParameterTable)
		{
			await _filingTableService.DataDeleteAsync(Guid.Parse(formulaSet.Id), conditions).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public async Task DeleteManyAsync(FormulaSet formulaSet, bool isDeleteMainData = true)
	{
		if (isDeleteMainData)
		{
			List<(string, string, object)> conditions = new List<(string, string, object)> { ("配方集名称", "=", formulaSet.Name) };
			await _filingTableService.DataDeleteAsync(Guid.Parse("ce2a46c6-0432-4697-9ed9-fac28493c28c"), conditions).ConfigureAwait(continueOnCapturedContext: false);
			if (!formulaSet.IsCreateParameterTable)
			{
				return;
			}
		}
		await _filingTableService.DeleteFilingTableAsync(Guid.Parse(formulaSet.Id)).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task CreateStructureAsync(FormulaSet formulaSet)
	{
		if (!formulaSet.IsCreateParameterTable)
		{
			return;
		}
		Guid tableId = Guid.Parse(formulaSet.Id);
		string name = "配方参数-" + formulaSet.Name;
		Guid folderId = Guid.Parse("d42d7a4e-a5fd-4479-b3de-780a106dad18");
		await _filingTableService.AddFilingTableAsync(folderId, name, 1, (FilingTable filingTable) =>
		{
			filingTable.Id = tableId;
			filingTable.CreateDateTime = DateTime.MinValue;
			filingTable.OperationMode = SelectMode.Include;
			filingTable.FunctionMode = SelectMode.Include;
			filingTable.FunctionTypes = new List<FilingTableFunctionType>();
			filingTable.ExtendedHeaders = Array.Empty<string>();
			filingTable.OperationTypes = new List<OperationType> { OperationType.数据备份 };
			filingTable.Enable = true;
		}).ConfigureAwait(continueOnCapturedContext: false);
		List<FilingTableField> fields = new List<FilingTableField>
		{
			new FilingTableField
			{
				Id = BuildSubFieldId(formulaSet.Id, "cb60f79f-d167-4d40-9357-e0f59df5329f"),
				FilingTableId = tableId,
				FieldName = "创建时间",
				FieldType = FieldType.日期,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = 0
			},
			new FilingTableField
			{
				Id = BuildSubFieldId(formulaSet.Id, "8c925d1d-ce03-4f3d-b132-4b329f6de54a"),
				FilingTableId = tableId,
				FieldName = "配方集名称",
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = 1
			},
			new FilingTableField
			{
				Id = BuildSubFieldId(formulaSet.Id, "9f1de9db-3586-4d8b-97a9-51f076ff6097"),
				FilingTableId = tableId,
				FieldName = "配方集描述",
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = 2
			},
			new FilingTableField
			{
				Id = BuildSubFieldId(formulaSet.Id, "1e8bbfb8-3d3b-4e03-9fc3-f543dee6f083"),
				FilingTableId = tableId,
				FieldName = "配方名称",
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = 3
			},
			new FilingTableField
			{
				Id = BuildSubFieldId(formulaSet.Id, "ebb7940c-185f-4965-9a0e-3ad52e017a5d"),
				FilingTableId = tableId,
				FieldName = "使用状态",
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = 4
			},
			new FilingTableField
			{
				Id = BuildSubFieldId(formulaSet.Id, "44a1683f-656f-4ac8-a221-0874784f132a"),
				FilingTableId = tableId,
				FieldName = "配方ID",
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = 5
			}
		};
		List<FormulaIngredient> list = await (from x in _configDbContext.FormulaIngredients
			where x.FormulaSetId == formulaSet.Id
			orderby x.Sort
			select x).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		int num = fields.Max((FilingTableField x) => x.Sort);
		foreach (FormulaIngredient item2 in list)
		{
			FilingTableField filingTableField = new FilingTableField
			{
				Id = BuildSubFieldId(formulaSet.Id, item2.Id),
				FilingTableId = tableId,
				FieldName = item2.Name,
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty
			};
			num = (filingTableField.Sort = num + 1);
			FilingTableField item = filingTableField;
			fields.Add(item);
		}
		await UpdateFieldsAsync(formulaSet.Id, new List<FilingTableField>(), fields).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task UpdateStructureAsync(string formulaSetId)
	{
		FormulaSet formulaSet = await _configDbContext.FormulaSets.FirstOrDefaultAsync((FormulaSet x) => x.Id == formulaSetId).ConfigureAwait(continueOnCapturedContext: false);
		if (formulaSet == null || !formulaSet.IsCreateParameterTable)
		{
			return;
		}
		Guid tableId = Guid.Parse(formulaSetId);
		List<FilingTableField> oldFields = await _filingTableRepository.GetFilingTableFieldsAsync(tableId).ConfigureAwait(continueOnCapturedContext: false);
		List<FilingTableField> newFields = oldFields.Where(IsFixedField).ToList();
		int sort = newFields.Max((FilingTableField x) => x.Sort);
		foreach (FormulaIngredient item2 in await (from x in _configDbContext.FormulaIngredients
			where x.FormulaSetId == formulaSetId
			orderby x.Sort
			select x).ToListAsync().ConfigureAwait(continueOnCapturedContext: false))
		{
			FilingTableField filingTableField = new FilingTableField
			{
				Id = BuildSubFieldId(formulaSetId, item2.Id),
				FilingTableId = tableId,
				FieldName = item2.Name,
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty
			};
			sort = (filingTableField.Sort = sort + 1);
			FilingTableField item = filingTableField;
			newFields.Add(item);
		}
		await UpdateFieldsAsync(formulaSetId, oldFields, newFields).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task CreateAsync(RuntimeFormula formula, FormulaSet formulaSet, bool hasMainData = false)
	{
		List<string> fields = new List<string> { "配方集名称", "配方集描述", "配方名称", "使用状态", "配方ID", "记录时间" };
		List<object?> data = new List<object>
		{
			formulaSet.Name,
			formulaSet.Remark,
			formula.Name,
			"未使用",
			formula.Id.ToString(),
			DateTime.Now
		};
		if (!hasMainData)
		{
			await _filingTableService.DataInsertAsync(Guid.Parse("ce2a46c6-0432-4697-9ed9-fac28493c28c"), fields, new List<List<object>> { data }).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!formulaSet.IsCreateParameterTable)
		{
			return;
		}
		List<(string, string, object)> conditions = new List<(string, string, object)> { ("配方ID", "=", formula.Id.ToString()) };
		if ((await _filingTableService.DataQueryAsync(Guid.Parse(formulaSet.Id), conditions).ConfigureAwait(continueOnCapturedContext: false)).Any())
		{
			return;
		}
		fields = new List<string> { "创建时间", "配方集名称", "配方集描述", "配方名称", "配方ID", "使用状态", "记录时间" };
		data = new List<object>
		{
			formula.UpdateTime,
			formulaSet.Name,
			formulaSet.Remark,
			formula.Name,
			formula.Id.ToString(),
			"未使用",
			DateTime.Now
		};
		List<FormulaDynamicFieldModel> dynamicFields = JsonConvert.DeserializeObject<List<FormulaDynamicFieldModel>>(formula.DynamicFields);
		foreach (FormulaIngredient item in await _configDbContext.FormulaIngredients.Where((FormulaIngredient a) => a.FormulaSetId == formulaSet.Id).ToListAsync().ConfigureAwait(continueOnCapturedContext: false))
		{
			fields.Add(item.Name);
			data.Add(GetIngredientValue(dynamicFields, item.Id));
		}
		await _filingTableService.DataInsertAsync(Guid.Parse(formulaSet.Id), fields, new List<List<object>> { data }).ConfigureAwait(continueOnCapturedContext: false);
	}

	private string GetIngredientValue(List<FormulaDynamicFieldModel> dynamicFields, string ingredientId)
	{
		FormulaDynamicFieldModel formulaDynamicFieldModel = dynamicFields.FirstOrDefault((FormulaDynamicFieldModel x) => x.Key == ingredientId);
		if (formulaDynamicFieldModel != null)
		{
			return formulaDynamicFieldModel.Value;
		}
		return string.Empty;
	}

	private async Task ResetOldUse(IVariableValue? old)
	{
		List<(string FieldName, string Operator, object? Value)> conditions = new List<(string, string, object)> { ("使用状态", "=", "使用中") };
		Dictionary<string, object?> data = new Dictionary<string, object> { { "使用状态", "未使用" } };
		await _filingTableService.DataUpdateAsync(Guid.Parse("ce2a46c6-0432-4697-9ed9-fac28493c28c"), conditions, data).ConfigureAwait(continueOnCapturedContext: false);
		if (old == null || old.Value == null)
		{
			return;
		}
		string text = old.Value.ToString();
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		string[] sections = text.Split('.');
		if (sections.Length != 2)
		{
			_logger.LogError("原使用中的配方名称 {Name} 格式有误。", text);
			return;
		}
		FormulaSet formulaSet = await _configDbContext.FormulaSets.FirstOrDefaultAsync((FormulaSet a) => a.Name == sections[0]).ConfigureAwait(continueOnCapturedContext: false);
		if (formulaSet != null && formulaSet.IsCreateParameterTable)
		{
			await _filingTableService.DataUpdateAsync(Guid.Parse(formulaSet.Id), conditions, data).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task SetNewUse(IVariableValue? newValue)
	{
		if (newValue != null && newValue.Value != null)
		{
			await SetNewUseStatus(newValue.Value.ToString()).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task SetNewUseStatus(string applyFormulaValue)
	{
		if (string.IsNullOrWhiteSpace(applyFormulaValue))
		{
			return;
		}
		string[] sections = applyFormulaValue.Split('.');
		if (sections.Length != 2)
		{
			_logger.LogError("新使用中的配方名称 {Name} 格式有误。", applyFormulaValue);
			return;
		}
		List<(string FieldName, string Operator, object? Value)> conditions = new List<(string, string, object)>
		{
			("配方集名称", "=", sections[0]),
			("配方名称", "=", sections[1])
		};
		Dictionary<string, object?> data = new Dictionary<string, object> { { "使用状态", "使用中" } };
		await _filingTableService.DataUpdateAsync(Guid.Parse("ce2a46c6-0432-4697-9ed9-fac28493c28c"), conditions, data).ConfigureAwait(continueOnCapturedContext: false);
		FormulaSet formulaSet = await _configDbContext.FormulaSets.FirstOrDefaultAsync((FormulaSet a) => a.Name == sections[0]).ConfigureAwait(continueOnCapturedContext: false);
		if (formulaSet != null && formulaSet.IsCreateParameterTable)
		{
			await _filingTableService.DataUpdateAsync(Guid.Parse(formulaSet.Id), conditions, data).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private string BuildSubFieldId(string formulaSetId, string fieldId)
	{
		return "IGDF_" + fieldId + "_" + formulaSetId;
	}

	private bool IsFixedField(FilingTableField field)
	{
		if (!(field.FieldName == "配方集名称") && !(field.FieldName == "配方集描述") && !(field.FieldName == "配方名称") && !(field.FieldName == "使用状态") && !(field.FieldName == "配方ID"))
		{
			return field.FieldName == "创建时间";
		}
		return true;
	}

	private async Task UpdateFieldsAsync(string tableId, List<FilingTableField> oldFields, List<FilingTableField> newFields)
	{
		await _filingTableRepository.DeleleFilingTableFieldsAsync(oldFields).ConfigureAwait(continueOnCapturedContext: false);
		await _filingTableRepository.AddFilingTableFieldsAsync(newFields).ConfigureAwait(continueOnCapturedContext: false);
		List<IDataMigrationProvider> migrationProviders = new List<IDataMigrationProvider>
		{
			new IngredientFieldMigrationProvider()
		};
		MigrateFillingField[] second = new MigrateFillingField[1] { DataMigratorHelper.ModelTimeField(migrationProviders, tableId) };
		IEnumerable<MigrateFillingField> fields = newFields.Select((FilingTableField x) => DataMigratorHelper.ConvertToMig(x, migrationProviders, tableId)).Concat(second);
		IEnumerable<MigrateFillingField> olds = oldFields.Select((FilingTableField x) => DataMigratorHelper.ConvertToMig(x, migrationProviders, tableId)).Concat(second);
		await DataMigratorHelper.RunMigratorAsync(_projectAccessor, _dataRuntimeConfig.GetCurrentProvider(), tableId, fields, olds, _logger).ConfigureAwait(continueOnCapturedContext: false);
	}
}
