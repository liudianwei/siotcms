using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.ConfigDb;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.Framework.AspNetCore.Users;
using CMS.Framework.Exceptions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.RuntimeDB;
using CMS.RuntimeDb.Models.Entities.Formulas;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.Formula.Abstractions.IServices;
using CMS.Unit.Formula.Helpers;
using CMS.Unit.Formula.Models.Consts;
using CMS.Unit.Formula.Models.Dtos.Projects;
using CMS.Unit.Formula.Models.Entities;
using CMS.Unit.Formula.Models.Entities.Projects;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using DatabaseSchemaReader.DataSchema;
using ExpressMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Formula.Services;

public class ProjectFormulaSetService : IProjectFormulaSetService
{
	private readonly ILogger _logger;

	private readonly ConfigDbContext _configDbContext;

	private readonly RuntimeDbContext _runtimeDbContext;

	private readonly IVariableQueryService _variableQueryService;

	private readonly IVariableConfigService _variableConfigService;

	private readonly ILanguageRoot _languageRoot;

	private readonly ICurrentUser _currentUser;

	private readonly CommonService _commonService;

	private readonly IDataFormulaService _dataFormulaService;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	private readonly IDataConfigService _dataConfigService;

	public ProjectFormulaSetService(ILogger<ProjectFormulaSetService> logger, ConfigDbContext configDbContext, RuntimeDbContext runtimeDbContext, IVariableQueryService variableQueryService, IVariableConfigService variableConfigService, ILanguageRoot languageRoot, ICurrentUser currentUser, CommonService commonService, IDataFormulaService dataFormulaService, IDataRuntimeConfig dataRuntimeConfig, IDataConfigService dataConfigService)
	{
		_configDbContext = configDbContext;
		_runtimeDbContext = runtimeDbContext;
		_logger = logger;
		_variableQueryService = variableQueryService;
		_variableConfigService = variableConfigService;
		_languageRoot = languageRoot;
		_currentUser = currentUser;
		_commonService = commonService;
		_dataFormulaService = dataFormulaService;
		_dataRuntimeConfig = dataRuntimeConfig;
		_dataConfigService = dataConfigService;
	}

	public async Task Create(FormulaSetCreateDto inDto)
	{
		if (await _configDbContext.FormulaSets.FirstOrDefaultAsync((FormulaSet a) => a.Name == inDto.Name).ConfigureAwait(continueOnCapturedContext: false) != null)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:NameExists", Array.Empty<object>()]);
		}
		FormulaSet entity = Mapper.Map<FormulaSetCreateDto, FormulaSet>(inDto);
		entity.UpdaterId = _currentUser?.UserId ?? string.Empty;
		await _configDbContext.AddAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
		await _dataFormulaService.CreateStructureAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task Copy(string id)
	{
		FormulaSet formulaSetEntity = await _configDbContext.FormulaSets.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		if (formulaSetEntity == null)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:TatgetNotExist", Array.Empty<object>()]);
		}
		List<FormulaIngredient> formulaIngredientEntitys = await (from b in _configDbContext.FormulaIngredients
			where b.FormulaSetId == id
			orderby b.Sort
			select b).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<CMS.Unit.Formula.Models.Entities.Projects.Formula> formulaEntitys = await (from b in _configDbContext.Formulas
			where b.FormulaSetId == id
			orderby b.Sort
			select b).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		string copyName = ToolHelper.GetCopyName(await (from a in _configDbContext.FormulaSets
			where a.Name.Contains(formulaSetEntity.Name)
			select a.Name).ToListAsync().ConfigureAwait(continueOnCapturedContext: false), formulaSetEntity.Name);
		FormulaSet copyFormulaSetEntity = new FormulaSet
		{
			Name = copyName,
			Remark = formulaSetEntity.Remark
		};
		await _configDbContext.AddAsync(copyFormulaSetEntity).ConfigureAwait(continueOnCapturedContext: false);
		List<string> ingredients = new List<string>();
		if (formulaIngredientEntitys.Count > 0)
		{
			foreach (FormulaIngredient item in formulaIngredientEntitys)
			{
				FormulaIngredient copyFormulaIngredientEntity = Mapper.Map<FormulaIngredient, FormulaIngredient>(item);
				copyFormulaIngredientEntity.Id = Guid.NewGuid().ToString();
				copyFormulaIngredientEntity.FormulaSetId = copyFormulaSetEntity.Id;
				await _configDbContext.AddAsync(copyFormulaIngredientEntity).ConfigureAwait(continueOnCapturedContext: false);
				ingredients.Add(copyFormulaIngredientEntity.Id);
			}
		}
		if (formulaEntitys != null)
		{
			foreach (CMS.Unit.Formula.Models.Entities.Projects.Formula item2 in formulaEntitys)
			{
				CMS.Unit.Formula.Models.Entities.Projects.Formula formula = Mapper.Map<CMS.Unit.Formula.Models.Entities.Projects.Formula, CMS.Unit.Formula.Models.Entities.Projects.Formula>(item2);
				formula.Id = Guid.NewGuid().ToString();
				formula.FormulaSetId = copyFormulaSetEntity.Id;
				formula.UpdaterId = _currentUser?.UserId ?? string.Empty;
				for (int num = 1; num < formula.DynamicFields.Count; num++)
				{
					formula.DynamicFields[num].Key = ingredients[num - 1];
				}
				await _configDbContext.AddAsync(formula).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
		await _dataFormulaService.CreateStructureAsync(copyFormulaSetEntity).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task Delete(string id)
	{
		FormulaSet entity = await _configDbContext.FormulaSets.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		if (entity != null)
		{
			List<FormulaIngredient> entities = await _configDbContext.FormulaIngredients.Where((FormulaIngredient a) => a.FormulaSetId == id).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
			_configDbContext.RemoveRange(entities);
			List<CMS.Unit.Formula.Models.Entities.Projects.Formula> entities2 = await _configDbContext.Formulas.Where((CMS.Unit.Formula.Models.Entities.Projects.Formula a) => a.FormulaSetId == id).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
			_configDbContext.RemoveRange(entities2);
			_configDbContext.Remove(entity);
			await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
			List<RuntimeFormula> entities3 = await _runtimeDbContext.RuntimeFormulas.Where((RuntimeFormula a) => a.FormulaSetId == id).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
			((DbContext)(object)_runtimeDbContext).RemoveRange((IEnumerable<object>)entities3);
			await ((DbContext)(object)_runtimeDbContext).SaveChangesAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
			await _dataFormulaService.DeleteManyAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public async Task Update(FormulaSetUpdateDto inDto)
	{
		FormulaSet entity = await _configDbContext.FormulaSets.FindAsync(inDto.Id).ConfigureAwait(continueOnCapturedContext: false);
		if (entity == null)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:TatgetNotExist", Array.Empty<object>()]);
		}
		string oldName = entity.Name;
		entity.Name = inDto.Name;
		entity.UpdaterId = _currentUser?.UserId ?? string.Empty;
		entity.Remark = inDto.Remark;
		_configDbContext.Update(entity);
		await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
		await _dataFormulaService.UpdateManyAsync(entity, oldName).ConfigureAwait(continueOnCapturedContext: false);
		await _commonService.RefreshCurrentEditorFormulaSetVariable(oldName, inDto.Name).ConfigureAwait(continueOnCapturedContext: false);
		await _commonService.RefreshCurrentApplyFormulaSetVariable(oldName, inDto.Name).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task FormulaIngredientSave(string id, List<FormulaIngredientDto> inDto)
	{
		foreach (FormulaIngredientDto item2 in inDto)
		{
			if (_dataConfigService.MatchedSpecialCharacters(item2.Name))
			{
				throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:NameIllegal", Array.Empty<object>()]);
			}
		}
		int oldMaxCount = 0;
		if (await _configDbContext.FormulaIngredients.FirstOrDefaultAsync().ConfigureAwait(continueOnCapturedContext: false) != null)
		{
			oldMaxCount = (await (from a in _configDbContext.FormulaIngredients
				group a by a.FormulaSetId into a
				select new
				{
					Key = a.Key,
					Count = a.Count()
				}).ToListAsync().ConfigureAwait(continueOnCapturedContext: false)).Select(a => a.Count).Max();
		}
		for (int num = 0; num < inDto.Count; num++)
		{
			inDto[num].Sort = num + 1;
		}
		List<string> list = (from a in inDto
			group a by a.Name into c
			where c.Count() > 1
			select c.Key).ToList();
		if (list.Count > 0)
		{
			throw new CMSArgumentException(string.Format(_languageRoot["Formula:ParameterValidation:NameDuplication", Array.Empty<object>()], list[0]));
		}
		IDbContextTransaction tran = await _configDbContext.Database.BeginTransactionAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			List<FormulaIngredient> source = await _configDbContext.FormulaIngredients.Where((FormulaIngredient a) => a.FormulaSetId == id).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
			List<string> first = source.Select((FormulaIngredient a) => a.Id).ToList();
			List<string> second = inDto.Select((FormulaIngredientDto a) => a.FormulaIngredientId).ToList();
			List<string> comIds = first.Intersect(second).ToList();
			List<FormulaIngredient> list2 = source.Where((FormulaIngredient a) => comIds.Contains(a.Id)).ToList();
			List<FormulaIngredient> entities = source.Where((FormulaIngredient a) => !comIds.Contains(a.Id)).ToList();
			List<FormulaIngredient> list3 = new List<FormulaIngredient>();
			foreach (FormulaIngredientDto item3 in inDto)
			{
				if (!comIds.Contains(item3.FormulaIngredientId))
				{
					FormulaIngredient formulaIngredient = Mapper.Map<FormulaIngredientDto, FormulaIngredient>(item3);
					formulaIngredient.Id = Guid.NewGuid().ToString();
					formulaIngredient.UpdaterId = _currentUser?.UserId ?? string.Empty;
					list3.Add(formulaIngredient);
				}
			}
			foreach (FormulaIngredient item in list2)
			{
				FormulaIngredientDto formulaIngredientDto = inDto.FirstOrDefault((FormulaIngredientDto a) => a.FormulaIngredientId == item.Id.ToString());
				item.Name = formulaIngredientDto.Name;
				item.VariableName = formulaIngredientDto.VariableName;
				item.MaxValue = formulaIngredientDto.MaxValue;
				item.MinValue = formulaIngredientDto.MinValue;
				item.Remark = formulaIngredientDto.Remark;
				item.Sort = formulaIngredientDto.Sort;
				item.UpdateTime = DateTime.Now;
				item.UpdaterId = _currentUser?.UserId ?? string.Empty;
			}
			_configDbContext.RemoveRange(entities);
			_configDbContext.UpdateRange(list2);
			_configDbContext.AddRange(list3);
			await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
			await _dataFormulaService.UpdateStructureAsync(id).ConfigureAwait(continueOnCapturedContext: false);
			await CreateIngredientSystemVariable(oldMaxCount).ConfigureAwait(continueOnCapturedContext: false);
			await tran.CommitAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			await tran.RollbackAsync().ConfigureAwait(continueOnCapturedContext: false);
			_logger.LogError("保存配方成分出现异常，详细信息:" + ex2.ToString());
			ExceptionDispatchInfo.Capture((ex as Exception) ?? throw ex).Throw();
		}
	}

	public async Task FormulaSave(FormulaSaveDto inDto)
	{
		for (int i = 0; i < inDto.FormulaInfos.Count; i++)
		{
			inDto.FormulaInfos[i].Sort = i + 1;
			inDto.FormulaInfos[i].FormulaName = inDto.FormulaInfos[i].DynamicFields[0].Value;
		}
		List<string> list = (from a in inDto.FormulaInfos
			group a by a.FormulaName into c
			where c.Count() > 1
			select c.Key).ToList();
		if (list.Count > 0)
		{
			throw new CMSArgumentException(string.Format(_languageRoot["Formula:ParameterValidation:NameDuplication", Array.Empty<object>()], list[0]));
		}
		await FormulaSaveParameterVerification(inDto).ConfigureAwait(continueOnCapturedContext: false);
		IDbContextTransaction tran = await _configDbContext.Database.BeginTransactionAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			List<CMS.Unit.Formula.Models.Entities.Projects.Formula> source = await _configDbContext.Formulas.Where((CMS.Unit.Formula.Models.Entities.Projects.Formula a) => a.FormulaSetId == inDto.FormulaSetId).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
			List<string> first = source.Select((CMS.Unit.Formula.Models.Entities.Projects.Formula a) => a.Id).ToList();
			List<string> second = inDto.FormulaInfos.Select((FormulaInfoDto a) => a.FormulaId).ToList();
			List<string> comIds = first.Intersect(second).ToList();
			List<CMS.Unit.Formula.Models.Entities.Projects.Formula> list2 = source.Where((CMS.Unit.Formula.Models.Entities.Projects.Formula a) => comIds.Contains(a.Id)).ToList();
			List<CMS.Unit.Formula.Models.Entities.Projects.Formula> entities = source.Where((CMS.Unit.Formula.Models.Entities.Projects.Formula a) => !comIds.Contains(a.Id)).ToList();
			List<CMS.Unit.Formula.Models.Entities.Projects.Formula> list3 = new List<CMS.Unit.Formula.Models.Entities.Projects.Formula>();
			foreach (FormulaInfoDto formulaInfo in inDto.FormulaInfos)
			{
				if (!comIds.Contains(formulaInfo.FormulaId))
				{
					CMS.Unit.Formula.Models.Entities.Projects.Formula formula = Mapper.Map<FormulaInfoDto, CMS.Unit.Formula.Models.Entities.Projects.Formula>(formulaInfo);
					formula.Id = Guid.NewGuid().ToString();
					formula.FormulaSetId = inDto.FormulaSetId;
					formula.UpdateTime = DateTime.Now;
					formula.UpdaterId = _currentUser?.UserId ?? string.Empty;
					list3.Add(formula);
				}
			}
			foreach (CMS.Unit.Formula.Models.Entities.Projects.Formula item in list2)
			{
				FormulaInfoDto formulaInfoDto = inDto.FormulaInfos.FirstOrDefault((FormulaInfoDto a) => a.FormulaId == item.Id.ToString());
				item.Name = formulaInfoDto.FormulaName;
				item.FormulaSetId = inDto.FormulaSetId;
				item.Sort = formulaInfoDto.Sort;
				item.DynamicFields = formulaInfoDto.DynamicFields;
				item.UpdateTime = DateTime.Now;
				item.UpdaterId = _currentUser?.UserId ?? string.Empty;
			}
			_configDbContext.RemoveRange(entities);
			_configDbContext.UpdateRange(list2);
			_configDbContext.AddRange(list3);
			await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
			await tran.CommitAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			await tran.RollbackAsync().ConfigureAwait(continueOnCapturedContext: false);
			_logger.LogError("保存配方成分出现异常，详细信息:" + ex2.ToString());
			ExceptionDispatchInfo.Capture((ex as Exception) ?? throw ex).Throw();
		}
	}

	public async Task CreateParameterTableSet(string id, bool isCreateParameterTable)
	{
		FormulaSet formulaSet = await _configDbContext.FormulaSets.FirstOrDefaultAsync((FormulaSet a) => a.Id == id).ConfigureAwait(continueOnCapturedContext: false);
		await DatabaseLimitCheck(id).ConfigureAwait(continueOnCapturedContext: false);
		bool isCreateParameterTable2 = formulaSet.IsCreateParameterTable;
		if (!isCreateParameterTable && isCreateParameterTable2)
		{
			await _dataFormulaService.DeleteManyAsync(formulaSet, isDeleteMainData: false).ConfigureAwait(continueOnCapturedContext: false);
			formulaSet.IsCreateParameterTable = isCreateParameterTable;
		}
		else if (isCreateParameterTable && !isCreateParameterTable2)
		{
			formulaSet.IsCreateParameterTable = isCreateParameterTable;
			await _dataFormulaService.CreateStructureAsync(formulaSet).ConfigureAwait(continueOnCapturedContext: false);
			List<RuntimeFormula> formulas = await _runtimeDbContext.RuntimeFormulas.Where((RuntimeFormula a) => a.FormulaSetId == id).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
			await _dataFormulaService.CreateManyAsync(formulas, hasMainData: true).ConfigureAwait(continueOnCapturedContext: false);
			RuntimeFormulaApplyRecord runtimeFormulaApplyRecord = await _runtimeDbContext.RuntimeFormulaApplyRecords.OrderByDescending((RuntimeFormulaApplyRecord a) => a.Id).FirstOrDefaultAsync().ConfigureAwait(continueOnCapturedContext: false);
			string text = ((runtimeFormulaApplyRecord == null) ? string.Empty : runtimeFormulaApplyRecord.FormulaName);
			foreach (RuntimeFormula item in formulas)
			{
				if (text == formulaSet.Name + "." + item.Name)
				{
					await _dataFormulaService.UpdateUseStatusAsync(text).ConfigureAwait(continueOnCapturedContext: false);
					break;
				}
			}
		}
		_configDbContext.Update(formulaSet);
		await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<FormulaSetDto> Get(string id)
	{
		return await _commonService.Get(id).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<FormulaSetDto> GetByName(string name)
	{
		return await _commonService.GetByName(name).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<List<FormulaSetDto>> GetAll(string? filter)
	{
		return await _commonService.GetAll(filter).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<List<FormulaIngredientDto>> GetAllFormulaIngredient(string id)
	{
		return await _commonService.GetAllFormulaIngredient(id).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<FormulaDto> GetAllFormula(string id)
	{
		FormulaDto dto = new FormulaDto
		{
			FormulaSetId = id
		};
		dto.DynamicFields.Add(new FormulaDynamicFieldModel
		{
			Key = "0",
			Value = "配方名称"
		});
		List<CMS.Unit.Formula.Models.Entities.Projects.Formula> entities = await (from a in _configDbContext.Formulas
			where a.FormulaSetId == id
			orderby a.Sort
			select a).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<FormulaIngredientDto> list = await GetAllFormulaIngredient(id).ConfigureAwait(continueOnCapturedContext: false);
		foreach (FormulaIngredientDto item3 in list)
		{
			dto.DynamicFields.Add(new FormulaDynamicFieldModel
			{
				Key = item3.FormulaIngredientId,
				Value = item3.Name
			});
		}
		foreach (CMS.Unit.Formula.Models.Entities.Projects.Formula item4 in entities)
		{
			FormulaInfoDto formulaInfoDto = new FormulaInfoDto();
			formulaInfoDto.FormulaId = item4.Id;
			formulaInfoDto.Sort = item4.Sort;
			new List<FormulaDynamicFieldModel>();
			formulaInfoDto.DynamicFields.Add(new FormulaDynamicFieldModel
			{
				Key = "0",
				Value = item4.Name
			});
			foreach (FormulaIngredientDto item2 in list)
			{
				FormulaDynamicFieldModel formulaDynamicFieldModel = item4.DynamicFields.FirstOrDefault((FormulaDynamicFieldModel a) => a.Key == item2.FormulaIngredientId);
				if (formulaDynamicFieldModel == null)
				{
					formulaInfoDto.DynamicFields.Add(new FormulaDynamicFieldModel
					{
						Key = item2.FormulaIngredientId,
						Value = "0"
					});
				}
				else
				{
					formulaInfoDto.DynamicFields.Add(new FormulaDynamicFieldModel
					{
						Key = item2.FormulaIngredientId,
						Value = formulaDynamicFieldModel.Value
					});
				}
			}
			dto.FormulaInfos.Add(formulaInfoDto);
		}
		return dto;
	}

	public async Task<List<CMS.Unit.Formula.Models.Entities.Projects.Formula>> GetAllFormula()
	{
		return await _commonService.GetAllFormula().ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task CreateIngredientSystemVariable(int oldCount)
	{
		int newCount = 0;
		if (await _configDbContext.FormulaIngredients.FirstOrDefaultAsync().ConfigureAwait(continueOnCapturedContext: false) != null)
		{
			newCount = (await (from a in _configDbContext.FormulaIngredients
				group a by a.FormulaSetId into a
				select new
				{
					Key = a.Key,
					Count = a.Count()
				}).ToListAsync().ConfigureAwait(continueOnCapturedContext: false)).Select(a => a.Count).Max();
		}
		if (newCount != oldCount)
		{
			List<string> list = new List<string>();
			for (int num = 1; num <= oldCount; num++)
			{
				list.Add($"{"Formula_Value"}{num}");
			}
			int[] ids = (await _variableQueryService.FindTagByNamesAsync(list).ConfigureAwait(continueOnCapturedContext: false)).Select((VarTag a) => a.Id).ToArray();
			await _variableConfigService.DeleteTagsAsync(ids).ConfigureAwait(continueOnCapturedContext: false);
			List<VarTag> list2 = new List<VarTag>();
			for (int num2 = 1; num2 <= newCount; num2++)
			{
				string name = $"{"Formula_Value"}{num2}";
				string desc = PluginConsts.SystemVariables["Formula_Value"];
				VariableInfo systemTag = VariableConsts.GetSystemTag(0, name, VariableDataType.String, desc, VariableScopeType.Client, ReadWriteMode.ReadWrite);
				list2.Add(new VarTag
				{
					Type = systemTag.Type,
					TunnelId = 1,
					Name = systemTag.Name,
					DataType = systemTag.DataType,
					Description = systemTag.Description,
					ScopeType = systemTag.ScopeType,
					Config = systemTag.Config
				});
			}
			if (list2.Count > 0)
			{
				await _variableConfigService.AddTagsAsync(list2.ToArray()).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	private async Task FormulaSaveParameterVerification(FormulaSaveDto inDto)
	{
		List<string> verifyExeMessages = new List<string>();
		List<FormulaIngredientDto> source = await GetAllFormulaIngredient(inDto.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
		foreach (FormulaInfoDto formulaInfo in inDto.FormulaInfos)
		{
			foreach (FormulaDynamicFieldModel itemDynamicField in formulaInfo.DynamicFields)
			{
				FormulaIngredientDto formulaIngredientDto = source.FirstOrDefault((FormulaIngredientDto a) => a.FormulaIngredientId == itemDynamicField.Key);
				if (formulaIngredientDto != null && decimal.TryParse(itemDynamicField.Value, out var result) && decimal.TryParse(formulaIngredientDto.MaxValue, out var result2) && decimal.TryParse(formulaIngredientDto.MinValue, out var result3) && (result > result2 || result < result3))
				{
					string item = string.Format(_languageRoot["Formula:ParameterValidation:ValueOutOfBounds", Array.Empty<object>()], formulaIngredientDto.Name, formulaIngredientDto.MinValue, formulaIngredientDto.MaxValue);
					verifyExeMessages.Add(item);
				}
			}
		}
		if (verifyExeMessages.Count > 0)
		{
			throw new Exception(string.Join(";", verifyExeMessages) ?? "");
		}
	}

	private async Task DatabaseLimitCheck(string id)
	{
		List<FormulaIngredient> list = await _configDbContext.FormulaIngredients.Where((FormulaIngredient a) => a.FormulaSetId == id).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		switch (KnowsDbCode.GetSqlType(_dataRuntimeConfig.GetCurrentProvider().Name))
		{
		case SqlType.MySql:
		{
			int num4 = 267;
			if (list.Count > num4)
			{
				throw new Exception(string.Format(_languageRoot["Formula:ParameterValidation:DatabaseColumnCountLimit", Array.Empty<object>()], num4.ToString()));
			}
			break;
		}
		case SqlType.SqlServer:
		{
			int num2 = 50;
			if (list.Count > num2)
			{
				throw new Exception(string.Format(_languageRoot["Formula:ParameterValidation:DatabaseColumnCountLimit", Array.Empty<object>()], num2.ToString()));
			}
			break;
		}
		case SqlType.PostgreSql:
		{
			int num3 = 50;
			if (list.Count > num3)
			{
				throw new Exception(string.Format(_languageRoot["Formula:ParameterValidation:DatabaseColumnCountLimit", Array.Empty<object>()], num3.ToString()));
			}
			break;
		}
		case SqlType.SQLite:
		{
			int num = 50;
			if (list.Count > num)
			{
				throw new Exception(string.Format(_languageRoot["Formula:ParameterValidation:DatabaseColumnCountLimit", Array.Empty<object>()], num.ToString()));
			}
			break;
		}
		default:
			throw new Exception(_languageRoot["Formula:ParameterValidation:DbNotSupport", Array.Empty<object>()]);
		}
	}
}
