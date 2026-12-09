using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.ConfigDb;
using CMS.Framework.AspNetCore.Users;
using CMS.Framework.Exceptions;
using CMS.RuntimeDB;
using CMS.RuntimeDb.Models.Entities.Formulas;
using CMS.Unit.Formula.Abstractions.IServices;
using CMS.Unit.Formula.Helpers;
using CMS.Unit.Formula.Models.Dtos.Projects;
using CMS.Unit.Formula.Models.Dtos.Runtimes;
using CMS.Unit.Formula.Models.Entities;
using CMS.Unit.Formula.Models.Entities.Projects;
using CMS.Unit.Formula.Models.Enums;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using ExpressMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Newtonsoft.Json;

namespace CMS.Unit.Formula.Services;

public class RuntimeFormulaService : IRuntimeFormulaService
{
	private readonly RuntimeDbContext _runtimeDbContext;

	private readonly IVariableTypeDeterminer _determiner;

	private readonly ICurrentUser _currentUser;

	private readonly ILanguageRoot _languageRoot;

	private readonly ILogger<RuntimeFormulaService> _logger;

	private readonly CommonService _commonService;

	private readonly IServiceProvider _serviceProvider;

	private readonly FormulaModuleLogManagerService _formulaModuleLogManagerService;

	private readonly ConfigDbContext _configDbContext;

	private readonly IDataFormulaService _dataFormulaService;

	public RuntimeFormulaService(RuntimeDbContext runtimeDbContext, IVariableTypeDeterminer determiner, ICurrentUser currentUser, ILanguageRoot languageRoot, ILogger<RuntimeFormulaService> logger, CommonService commonService, IServiceProvider serviceProvider, FormulaModuleLogManagerService formulaModuleLogManagerService, ConfigDbContext configDbContext, IDataFormulaService dataFormulaService)
	{
		_runtimeDbContext = runtimeDbContext;
		_determiner = determiner;
		_currentUser = currentUser;
		_languageRoot = languageRoot;
		_logger = logger;
		_commonService = commonService;
		_serviceProvider = serviceProvider;
		_formulaModuleLogManagerService = formulaModuleLogManagerService;
		_configDbContext = configDbContext;
		_dataFormulaService = dataFormulaService;
	}

	public async Task LoadTemplateFormula()
	{
		if (await _runtimeDbContext.RuntimeFormulaApplyRecords.FirstOrDefaultAsync((RuntimeFormulaApplyRecord a) => a.FormulaName == "模版配方数据初始化标识").ConfigureAwait(continueOnCapturedContext: false) != null)
		{
			return;
		}
		List<CMS.Unit.Formula.Models.Entities.Projects.Formula> list = await _commonService.GetAllFormula().ConfigureAwait(continueOnCapturedContext: false);
		List<RuntimeFormula> runtimeFormulas = new List<RuntimeFormula>();
		foreach (CMS.Unit.Formula.Models.Entities.Projects.Formula item in list)
		{
			RuntimeFormula runtimeFormula = new RuntimeFormula();
			runtimeFormula.FormulaSetId = item.FormulaSetId;
			runtimeFormula.DynamicFields = JsonConvert.SerializeObject(item.DynamicFields);
			runtimeFormula.Name = item.Name;
			runtimeFormula.UpdaterId = item.UpdaterId;
			runtimeFormulas.Add(runtimeFormula);
		}
		await ((DbContext)(object)_runtimeDbContext).AddRangeAsync((IEnumerable<object>)runtimeFormulas, default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		RuntimeFormulaApplyRecord runtimeFormulaApplyRecord = new RuntimeFormulaApplyRecord();
		runtimeFormulaApplyRecord.FormulaId = 0L;
		runtimeFormulaApplyRecord.FormulaName = "模版配方数据初始化标识";
		await ((DbContext)(object)_runtimeDbContext).AddRangeAsync(new object[1] { runtimeFormulaApplyRecord }).ConfigureAwait(continueOnCapturedContext: false);
		await ((DbContext)(object)_runtimeDbContext).SaveChangesAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		await _dataFormulaService.CreateManyAsync(runtimeFormulas).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task Create(RuntimeFormulaCreateDto inDto)
	{
		RuntimeFormula entity = await _runtimeDbContext.RuntimeFormulas.FirstOrDefaultAsync((RuntimeFormula a) => a.FormulaSetId == inDto.FormulaSetId && a.Name == inDto.Name).ConfigureAwait(continueOnCapturedContext: false);
		if (entity != null)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:NameExists", Array.Empty<object>()]);
		}
		entity = new RuntimeFormula();
		entity.Name = inDto.Name;
		entity.FormulaSetId = inDto.FormulaSetId;
		entity.UpdaterId = _currentUser?.UserId ?? string.Empty;
		entity.DynamicFields = JsonConvert.SerializeObject(new List<FormulaDynamicFieldModel>());
		await ((DbContext)(object)_runtimeDbContext).AddAsync(entity, default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		await ((DbContext)(object)_runtimeDbContext).SaveChangesAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		await _dataFormulaService.CreateAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		if (await IsCurrentFormulaSet(entity).ConfigureAwait(continueOnCapturedContext: false) && await _runtimeDbContext.RuntimeFormulas.Where((RuntimeFormula a) => a.FormulaSetId == entity.FormulaSetId).CountAsync().ConfigureAwait(continueOnCapturedContext: false) == 1)
		{
			await SetInitCurrentFormulaVariable(entity).ConfigureAwait(continueOnCapturedContext: false);
		}
		await AddFormulaModuleLog(FormulaModuleLogType.配方新增, (await _commonService.Get(entity.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false)).Name, inDto.Name).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task Save(RuntimeFormulaIngredientSaveDto inDto)
	{
		RuntimeFormula entity = await _runtimeDbContext.RuntimeFormulas.FindAsync(inDto.Id).ConfigureAwait(continueOnCapturedContext: false);
		if (entity == null)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:TatgetNotExist", Array.Empty<object>()]);
		}
		FormulaSaveParameterVerification(inDto);
		RuntimeFormulaIngredientDto oldFormulaIngredient = await Get(inDto.Id).ConfigureAwait(continueOnCapturedContext: false);
		List<FormulaDynamicFieldModel> dynamicFields = new List<FormulaDynamicFieldModel>();
		foreach (RuntimeFormulaIngredientInfoDto formulaIngredientInfo in inDto.FormulaIngredientInfos)
		{
			FormulaDynamicFieldModel item = new FormulaDynamicFieldModel
			{
				Key = formulaIngredientInfo.FormulaIngredientId,
				Value = formulaIngredientInfo.Value.ToString()
			};
			dynamicFields.Add(item);
		}
		entity.DynamicFields = JsonConvert.SerializeObject(dynamicFields);
		entity.UpdaterId = _currentUser?.UserId ?? string.Empty;
		((DbContext)(object)_runtimeDbContext).Update(entity);
		await ((DbContext)(object)_runtimeDbContext).SaveChangesAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		await _dataFormulaService.UpdateAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		await UpdateCurrentFormulaIngredientVariable(entity, dynamicFields).ConfigureAwait(continueOnCapturedContext: false);
		await AddModuleLogForIngredienModify((await _commonService.Get(entity.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false)).Name, entity.Name, oldFormulaIngredient, inDto).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task Update(RuntimeFormulaNameDto inDto)
	{
		RuntimeFormula entity = await _runtimeDbContext.RuntimeFormulas.FindAsync(inDto.Id).ConfigureAwait(continueOnCapturedContext: false);
		if (entity == null)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:TatgetNotExist", Array.Empty<object>()]);
		}
		if (await _runtimeDbContext.RuntimeFormulas.FirstOrDefaultAsync((RuntimeFormula a) => a.FormulaSetId == entity.FormulaSetId && a.Name == inDto.Name && a.Id != entity.Id).ConfigureAwait(continueOnCapturedContext: false) != null)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:NameExists", Array.Empty<object>()]);
		}
		string oldName = entity.Name;
		entity.Name = inDto.Name;
		entity.UpdaterId = _currentUser?.UserId ?? string.Empty;
		((DbContext)(object)_runtimeDbContext).Update(entity);
		await ((DbContext)(object)_runtimeDbContext).SaveChangesAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		await _commonService.RefreshCurrentApplyFormulaVariable(inDto.Id, oldName, inDto.Name).ConfigureAwait(continueOnCapturedContext: false);
		await _commonService.RefreshCurrentEditingFormulaVariable(oldName, inDto.Name).ConfigureAwait(continueOnCapturedContext: false);
		await _dataFormulaService.UpdateAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task Apply(long id)
	{
		_ = 6;
		try
		{
			Dictionary<string, object?> writeValue = new Dictionary<string, object>();
			RuntimeFormula entity = await _runtimeDbContext.RuntimeFormulas.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false);
			FormulaSetDto formulaSet = await _commonService.Get(entity.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
			List<FormulaIngredientDto> list = await _commonService.GetAllFormulaIngredient(entity.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
			List<FormulaDynamicFieldModel> source = JsonConvert.DeserializeObject<List<FormulaDynamicFieldModel>>(entity.DynamicFields);
			string applyFormula = formulaSet.Name + "." + entity.Name;
			writeValue.Add("Formula_CurrentPosition", applyFormula);
			foreach (FormulaIngredientDto item in list)
			{
				FormulaDynamicFieldModel formulaDynamicFieldModel = source.FirstOrDefault((FormulaDynamicFieldModel a) => a.Key == item.FormulaIngredientId);
				if (!string.IsNullOrWhiteSpace(item?.VariableName))
				{
					writeValue.Add(item.VariableName, formulaDynamicFieldModel?.Value ?? string.Empty);
				}
			}
			if ((await _determiner.WriteVariableAsync(writeValue, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false)).Code != ReadWriteCodeResult.Success)
			{
				throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:Fail", Array.Empty<object>()]);
			}
			await AddFormulaModuleLog(FormulaModuleLogType.配方应用, formulaSet.Name, entity.Name).ConfigureAwait(continueOnCapturedContext: false);
			RuntimeFormulaApplyRecord entity2 = new RuntimeFormulaApplyRecord
			{
				FormulaId = id,
				FormulaName = applyFormula
			};
			await ((DbContext)(object)_runtimeDbContext).AddAsync(entity2, default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
			await ((DbContext)(object)_runtimeDbContext).SaveChangesAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "配方应用失败，日志模块出现异常");
			throw new Exception(_languageRoot["Formula:ParameterValidation:ApplyFail", Array.Empty<object>()]);
		}
	}

	public async Task SwitchById(long id)
	{
		RuntimeFormula runtimeFormula = await _runtimeDbContext.RuntimeFormulas.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		if (runtimeFormula != null)
		{
			await ActionExecut(FormulaActionType.SwitchByFormulaName, runtimeFormula.Name).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public async Task<RuntimeFormula> Copy(long id, string name)
	{
		RuntimeFormula entity = await _runtimeDbContext.RuntimeFormulas.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		if (entity == null)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:TatgetNotExist", Array.Empty<object>()]);
		}
		if (await _runtimeDbContext.RuntimeFormulas.FirstOrDefaultAsync((RuntimeFormula a) => a.FormulaSetId == entity.FormulaSetId && a.Name == name).ConfigureAwait(continueOnCapturedContext: false) != null)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:NameExists", Array.Empty<object>()]);
		}
		await (from a in _runtimeDbContext.RuntimeFormulas
			where EF.Functions.Like(a.Name, $"%{entity.Name}")
			select a.Name).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		RuntimeFormula copyEntity = Mapper.Map<RuntimeFormula, RuntimeFormula>(entity);
		copyEntity.Id = 0L;
		copyEntity.Name = name;
		copyEntity.UpdateTime = DateTime.Now;
		entity.UpdaterId = _currentUser?.UserId ?? string.Empty;
		await ((DbContext)(object)_runtimeDbContext).AddAsync(copyEntity, default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		await ((DbContext)(object)_runtimeDbContext).SaveChangesAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		await _dataFormulaService.CreateAsync(copyEntity).ConfigureAwait(continueOnCapturedContext: false);
		await AddFormulaModuleLog(FormulaModuleLogType.配方副本, (await _commonService.Get(entity.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false)).Name, entity.Name).ConfigureAwait(continueOnCapturedContext: false);
		return copyEntity;
	}

	public async Task Delete(long id, bool isAction = false)
	{
		RuntimeFormula entity = await _runtimeDbContext.RuntimeFormulas.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		if (entity != null)
		{
			if (await IsCurrentFormula(entity).ConfigureAwait(continueOnCapturedContext: false) && !isAction)
			{
				await ActionExecut(FormulaActionType.Delete, "").ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			((DbContext)(object)_runtimeDbContext).Remove(entity);
			await ((DbContext)(object)_runtimeDbContext).SaveChangesAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
			await _dataFormulaService.DeleteAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
			await AddFormulaModuleLog(FormulaModuleLogType.配方删除, (await _commonService.Get(entity.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false)).Name, entity.Name).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public async Task<RuntimeFormulaIngredientDto> Get(long id)
	{
		return await Get(await _runtimeDbContext.RuntimeFormulas.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<List<RuntimeFormulaNameDto>> GetAllFormulaName(string formulaSetId, string? filter)
	{
		return Mapper.Map<List<RuntimeFormula>, List<RuntimeFormulaNameDto>>(await (from c in _runtimeDbContext.RuntimeFormulas.Where((RuntimeFormula b) => b.FormulaSetId == formulaSetId).WhereIf(!string.IsNullOrEmpty(filter), (RuntimeFormula a) => EF.Functions.Like(a.Name, $"%{filter}%"))
			orderby c.Id
			select c).ToListAsync().ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task ImportAsync(Stream stream, string formulaSetId)
	{
		await Import(await _commonService.Get(formulaSetId).ConfigureAwait(continueOnCapturedContext: false), stream).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<Stream> ExportAsync(string formulaSetId)
	{
		return await Export(await _commonService.Get(formulaSetId).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<RuntimeFormulaIngredientDto> Get(RuntimeFormula entity)
	{
		List<FormulaDynamicFieldModel> entityDynamicFields = JsonConvert.DeserializeObject<List<FormulaDynamicFieldModel>>(entity.DynamicFields);
		List<FormulaIngredientDto> list = await _commonService.GetAllFormulaIngredient(entity.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
		RuntimeFormulaIngredientDto runtimeFormulaIngredientDto = new RuntimeFormulaIngredientDto
		{
			Id = entity.Id,
			FormulaSetId = entity.FormulaSetId
		};
		foreach (FormulaIngredientDto item in list)
		{
			RuntimeFormulaIngredientInfoDto runtimeFormulaIngredientInfoDto = Mapper.Map<FormulaIngredientDto, RuntimeFormulaIngredientInfoDto>(item);
			runtimeFormulaIngredientInfoDto.Value = entityDynamicFields.FirstOrDefault((FormulaDynamicFieldModel a) => a.Key == item.FormulaIngredientId)?.Value;
			runtimeFormulaIngredientDto.FormulaIngredientInfos.Add(runtimeFormulaIngredientInfoDto);
		}
		return runtimeFormulaIngredientDto;
	}

	private async Task AddModuleLogForIngredienModify(string formulaSetName, string formulaName, RuntimeFormulaIngredientDto oldInfo, RuntimeFormulaIngredientSaveDto newInfo)
	{
		List<(string, string, string)> list = new List<(string, string, string)>();
		for (int i = 0; i < oldInfo.FormulaIngredientInfos.Count; i++)
		{
			if (oldInfo.FormulaIngredientInfos[i].Value != newInfo.FormulaIngredientInfos[i].Value)
			{
				list.Add((oldInfo.FormulaIngredientInfos[i].Name, oldInfo.FormulaIngredientInfos[i].Value, newInfo.FormulaIngredientInfos[i].Value));
			}
		}
		if (list.Count > 0)
		{
			await AddFormulaModuleLog(FormulaModuleLogType.配方更新, formulaSetName, formulaName, list).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task AddFormulaModuleLog(FormulaModuleLogType formulaModuleLogType, string formulaSetName, string formulaName, List<(string IngredientName, string OldValue, string NewValue)>? ingredientChangeValues = null)
	{
		await _formulaModuleLogManagerService.AddFormulaModuleLog(formulaModuleLogType, formulaSetName, formulaName, _currentUser.UserAccount, ingredientChangeValues).ConfigureAwait(continueOnCapturedContext: false);
	}

	private void FormulaSaveParameterVerification(RuntimeFormulaIngredientSaveDto inDto)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (RuntimeFormulaIngredientInfoDto formulaIngredientInfo in inDto.FormulaIngredientInfos)
		{
			if (string.IsNullOrWhiteSpace(formulaIngredientInfo.Value))
			{
				list.Add(string.Format(_languageRoot["Formula:ParameterValidation:IsNullOrWhiteSpace", Array.Empty<object>()], formulaIngredientInfo.Name));
			}
			if (decimal.TryParse(formulaIngredientInfo.Value, out var result) && decimal.TryParse(formulaIngredientInfo.MaxValue, out var result2) && decimal.TryParse(formulaIngredientInfo.MinValue, out var result3) && (result > result2 || result < result3))
			{
				string item = string.Format(_languageRoot["Formula:ParameterValidation:ValueOutOfBounds", Array.Empty<object>()], formulaIngredientInfo.Name, formulaIngredientInfo.MinValue, formulaIngredientInfo.MaxValue);
				list2.Add(item);
			}
		}
		if (list.Count > 0)
		{
			throw new Exception(string.Join(";", list) ?? "");
		}
		if (list2.Count > 0)
		{
			throw new Exception(string.Join(";", list2) ?? "");
		}
	}

	public async Task SetInitCurrentFormulaVariable(RuntimeFormula runtimeFormula)
	{
		FormulaSetDto formulaSet = await _commonService.Get(runtimeFormula.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
		if (formulaSet != null)
		{
			List<RuntimeFormulaNameDto> list = await GetAllFormulaName(formulaSet.Id, string.Empty).ConfigureAwait(continueOnCapturedContext: false);
			Dictionary<string, object?> writeValue = new Dictionary<string, object> { { "Formula_CurrentTemplateName", formulaSet.Name } };
			if (list.Count != 0)
			{
				writeValue.Add("Formula_CurrentName", list[0].Name);
			}
			RuntimeFormulaApplyRecord runtimeFormulaApplyRecord = await _runtimeDbContext.RuntimeFormulaApplyRecords.OrderByDescending((RuntimeFormulaApplyRecord x) => x.Id).FirstOrDefaultAsync((RuntimeFormulaApplyRecord y) => y.FormulaName != "模版配方数据初始化标识").ConfigureAwait(continueOnCapturedContext: false);
			if (runtimeFormulaApplyRecord != null)
			{
				writeValue.Add("Formula_CurrentPosition", runtimeFormulaApplyRecord.FormulaName);
			}
			await _determiner.WriteVariableAsync(writeValue, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
			await ActionExecut(FormulaActionType.SwitchByFormulaSetName, formulaSet.Name).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public async Task UpdateCurrentFormulaIngredientVariable(RuntimeFormula entity, List<FormulaDynamicFieldModel> dynamicFields)
	{
		FormulaSet formulaSet = await _configDbContext.FormulaSets.FindAsync(entity.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
		if (formulaSet == null)
		{
			return;
		}
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[2] { "Formula_CurrentTemplateName", "Formula_CurrentName" }).ConfigureAwait(continueOnCapturedContext: false);
		if (readWriteResult.Code != ReadWriteCodeResult.Success)
		{
			return;
		}
		string text = ((readWriteResult == null || readWriteResult.Content["Formula_CurrentTemplateName"]?.Value == null) ? string.Empty : readWriteResult.Content["Formula_CurrentTemplateName"].Value.ToString());
		if (formulaSet.Name != text)
		{
			return;
		}
		string text2 = ((readWriteResult == null || readWriteResult.Content["Formula_CurrentName"]?.Value == null) ? string.Empty : readWriteResult.Content["Formula_CurrentName"].Value.ToString());
		if (!(entity.Name != text2))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			for (int i = 0; i < dynamicFields.Count; i++)
			{
				dictionary.Add($"{"Formula_Value"}{i + 1}", dynamicFields[i].Value);
			}
			if (dictionary.Count > 0)
			{
				await _determiner.WriteVariableAsync(dictionary, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	public async Task SetInitCurrentApplyFormulaVariable()
	{
		Dictionary<string, object?> writeValue = new Dictionary<string, object>();
		RuntimeFormulaApplyRecord runtimeFormulaApplyRecord = await _runtimeDbContext.RuntimeFormulaApplyRecords.OrderByDescending((RuntimeFormulaApplyRecord x) => x.Id).FirstOrDefaultAsync((RuntimeFormulaApplyRecord y) => y.FormulaName != "模版配方数据初始化标识").ConfigureAwait(continueOnCapturedContext: false);
		if (runtimeFormulaApplyRecord != null)
		{
			writeValue.Add("Formula_CurrentPosition", runtimeFormulaApplyRecord.FormulaName);
		}
		await _determiner.WriteVariableAsync(writeValue, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<bool> ActionExecutSwitchVarify()
	{
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>> currentEditorFormulaSetNameVariable = await _determiner.ReadVariableAsync(new string[1] { "Formula_CurrentTemplateName" }).ConfigureAwait(continueOnCapturedContext: false);
		if (currentEditorFormulaSetNameVariable == null || currentEditorFormulaSetNameVariable.Code != ReadWriteCodeResult.Success)
		{
			_logger.LogError($"ActionExecutSwitchVarify-读取当前编辑配方集变量信息失败，读取的变量名结果码：{currentEditorFormulaSetNameVariable?.Code} ，结果的Json序列化信息：{JsonConvert.SerializeObject(currentEditorFormulaSetNameVariable)}");
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaSetVareiableReadFail", Array.Empty<object>()]);
		}
		string currentEditorFormulaSetName = currentEditorFormulaSetNameVariable.Content["Formula_CurrentTemplateName"]?.Value?.ToString();
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[1] { "Formula_CurrentName" }).ConfigureAwait(continueOnCapturedContext: false);
		if (readWriteResult == null || readWriteResult.Code != ReadWriteCodeResult.Success)
		{
			_logger.LogError($"ActionExecutSwitchVarify-读取当前编辑配方变量信息失败，读取的变量名结果码：{currentEditorFormulaSetNameVariable?.Code} ，结果的Json序列化信息：{JsonConvert.SerializeObject(currentEditorFormulaSetNameVariable)}");
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaVareiableReadFail", Array.Empty<object>()]);
		}
		string currentEditorFormulaName = readWriteResult.Content["Formula_CurrentName"]?.Value?.ToString();
		if (string.IsNullOrWhiteSpace(currentEditorFormulaName))
		{
			return true;
		}
		FormulaSetDto currentEditorFormulaSetEntity = await _commonService.GetByName(currentEditorFormulaSetName).ConfigureAwait(continueOnCapturedContext: false);
		if (currentEditorFormulaSetEntity != null)
		{
			_ = currentEditorFormulaSetEntity.Id;
		}
		else
		{
			_ = string.Empty;
		}
		RuntimeFormula runtimeFormula = (await (from a in _runtimeDbContext.RuntimeFormulas
			where a.FormulaSetId == currentEditorFormulaSetEntity.Id
			orderby a.Id
			select a).ToListAsync().ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault((RuntimeFormula a) => a.Name == currentEditorFormulaName);
		if (runtimeFormula == null)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaNotFound", Array.Empty<object>()]);
		}
		return await SwitchVarify(currentEditorFormulaSetEntity, runtimeFormula, currentEditorFormulaSetName, currentEditorFormulaName).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<string> ActionExecut(FormulaActionType actionType, string param)
	{
		string result = string.Empty;
		try
		{
			ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[1] { "Formula_CurrentTemplateName" }).ConfigureAwait(continueOnCapturedContext: false);
			if (readWriteResult == null || readWriteResult.Code != ReadWriteCodeResult.Success)
			{
				throw new Exception(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaSetVareiableReadFail", Array.Empty<object>()]);
			}
			string currentEditorFormulaSetName = readWriteResult.Content["Formula_CurrentTemplateName"]?.Value?.ToString();
			ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult2 = await _determiner.ReadVariableAsync(new string[1] { "Formula_CurrentName" }).ConfigureAwait(continueOnCapturedContext: false);
			if (readWriteResult2 == null || readWriteResult2.Code != ReadWriteCodeResult.Success)
			{
				throw new Exception(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaVareiableReadFail", Array.Empty<object>()]);
			}
			string currentEditorFormulaName = readWriteResult2.Content["Formula_CurrentName"]?.Value?.ToString();
			if (string.IsNullOrWhiteSpace(currentEditorFormulaName) && actionType != FormulaActionType.Create && actionType != FormulaActionType.SwitchByFormulaSetName)
			{
				throw new Exception(_languageRoot["Formula:ParameterValidation:FormulaSetNotHasFormula", Array.Empty<object>()]);
			}
			FormulaSetDto currentEditorFormulaSetEntity = await _commonService.GetByName(currentEditorFormulaSetName).ConfigureAwait(continueOnCapturedContext: false);
			if (currentEditorFormulaSetEntity != null)
			{
				_ = currentEditorFormulaSetEntity.Id;
			}
			else
			{
				_ = string.Empty;
			}
			List<RuntimeFormula> list = await (from a in _runtimeDbContext.RuntimeFormulas
				where a.FormulaSetId == currentEditorFormulaSetEntity.Id
				orderby a.Id
				select a).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
			RuntimeFormula runtimeFormula = list.FirstOrDefault((RuntimeFormula a) => a.Name == currentEditorFormulaName);
			if (runtimeFormula == null && actionType != FormulaActionType.Create && actionType != FormulaActionType.Copy && actionType != FormulaActionType.SwitchByFormulaSetName)
			{
				throw new Exception(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaNotFound", Array.Empty<object>()]);
			}
			RuntimeFormula targetFormulaEntity = null;
			switch (actionType)
			{
			case FormulaActionType.ToFirst:
				targetFormulaEntity = list[0];
				break;
			case FormulaActionType.ToPrevious:
				targetFormulaEntity = ActionExecutToPreviousDealWith(list, runtimeFormula);
				break;
			case FormulaActionType.ToNext:
				targetFormulaEntity = ActionExecutToNextDealWith(list, runtimeFormula);
				break;
			case FormulaActionType.ToLast:
				targetFormulaEntity = list[list.Count - 1];
				break;
			case FormulaActionType.SwitchByFormulaSetName:
			{
				(RuntimeFormula, FormulaSet) tuple = await ActionExecutSwitchByFormulaSetNameDealWith(list, runtimeFormula, param).ConfigureAwait(continueOnCapturedContext: false);
				(targetFormulaEntity, _) = tuple;
				if (targetFormulaEntity == null && currentEditorFormulaName != tuple.Item2.Name)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("Formula_CurrentTemplateName", tuple.Item2.Name);
					dictionary.Add("Formula_CurrentName", null);
					await _determiner.WriteVariableAsync(dictionary, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
					return result;
				}
				currentEditorFormulaSetName = tuple.Item2.Name;
				_ = tuple.Item2.Id;
				break;
			}
			case FormulaActionType.SwitchByFormulaName:
				targetFormulaEntity = ActionExecutSwitchByFormulaNameDealWith(list, currentEditorFormulaSetEntity, param);
				break;
			case FormulaActionType.Create:
				await ActionExecutCreateDealWith(list, currentEditorFormulaSetEntity, param).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case FormulaActionType.Save:
				await ActionExecutSaveDealWith(runtimeFormula).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case FormulaActionType.Read:
				await ActionExecutReadDealWith(runtimeFormula).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case FormulaActionType.Apply:
				await ActionExecutApplyDealWith(currentEditorFormulaSetEntity, runtimeFormula, currentEditorFormulaSetName, currentEditorFormulaName).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case FormulaActionType.Copy:
				targetFormulaEntity = await Copy(runtimeFormula.Id, param).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case FormulaActionType.Delete:
				await ActionExecutDeleteDealWith(currentEditorFormulaSetEntity, currentEditorFormulaName).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case FormulaActionType.UpdateFormulaName:
				if (string.IsNullOrWhiteSpace(param))
				{
					throw new Exception(_languageRoot["Formula:ParameterValidation:FormulaNameIsNullOrWhiteSpace", Array.Empty<object>()]);
				}
				await UpdateFormulaName(currentEditorFormulaSetEntity, currentEditorFormulaName, param).ConfigureAwait(continueOnCapturedContext: false);
				break;
			}
			if (targetFormulaEntity != null)
			{
				await ClearIngredientVariableValue().ConfigureAwait(continueOnCapturedContext: false);
				Dictionary<string, object?> writeValue = new Dictionary<string, object>();
				if (targetFormulaEntity.FormulaSetId != currentEditorFormulaSetEntity.Id)
				{
					writeValue.Add("Formula_CurrentTemplateName", (await _commonService.GetByName(currentEditorFormulaSetName).ConfigureAwait(continueOnCapturedContext: false)).Name);
				}
				writeValue.Add("Formula_CurrentName", targetFormulaEntity.Name);
				RuntimeFormulaIngredientDto runtimeFormulaIngredient = await Get(targetFormulaEntity.Id).ConfigureAwait(continueOnCapturedContext: false);
				List<FormulaIngredientDto> formulaIngredients = await _commonService.GetAllFormulaIngredient(targetFormulaEntity.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
				int i;
				for (i = 0; i < formulaIngredients.Count; i++)
				{
					RuntimeFormulaIngredientInfoDto runtimeFormulaIngredientInfoDto = runtimeFormulaIngredient.FormulaIngredientInfos.FirstOrDefault((RuntimeFormulaIngredientInfoDto a) => a.FormulaIngredientId == formulaIngredients[i].FormulaIngredientId);
					if (runtimeFormulaIngredientInfoDto != null)
					{
						writeValue.Add($"{"Formula_Value"}{i + 1}", runtimeFormulaIngredientInfoDto.Value);
					}
				}
				if (writeValue.Count > 0)
				{
					await _determiner.WriteVariableAsync(writeValue, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "执行配方动作失败");
			result = ex.Message;
		}
		return result;
	}

	public async Task ImportToCurrentSetAsync(Stream stream)
	{
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[1] { "Formula_CurrentTemplateName" }).ConfigureAwait(continueOnCapturedContext: false);
		if (readWriteResult == null || readWriteResult.Code != ReadWriteCodeResult.Success)
		{
			throw new Exception(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaSetVareiableReadFail", Array.Empty<object>()]);
		}
		string name = readWriteResult.Content["Formula_CurrentTemplateName"].Value.ToString();
		await Import(await _commonService.GetByName(name).ConfigureAwait(continueOnCapturedContext: false), stream).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<Stream> ExportCurrentSetAsync()
	{
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[1] { "Formula_CurrentTemplateName" }).ConfigureAwait(continueOnCapturedContext: false);
		if (readWriteResult == null || readWriteResult.Code != ReadWriteCodeResult.Success)
		{
			throw new Exception(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaSetVareiableReadFail", Array.Empty<object>()]);
		}
		string name = readWriteResult.Content["Formula_CurrentTemplateName"].Value.ToString();
		return await Export(await _commonService.GetByName(name).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task ClearIngredientVariableValue()
	{
		long num = await _commonService.GetIngredientGroupMaxCount().ConfigureAwait(continueOnCapturedContext: false);
		if (num > 0)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			for (int i = 0; i < num; i++)
			{
				dictionary.Add($"{"Formula_Value"}{i + 1}", "");
			}
			await _determiner.WriteVariableAsync(dictionary, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task Import(FormulaSetDto? formulaSet, Stream stream)
	{
		string formulaSetId = ((formulaSet == null) ? string.Empty : formulaSet.Id);
		List<RuntimeFormula> formulas = await (from a in _runtimeDbContext.RuntimeFormulas
			where a.FormulaSetId == formulaSetId
			orderby a.Id
			select a).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<FormulaIngredient> ingredients = await (from a in _configDbContext.FormulaIngredients
			where a.FormulaSetId == formulaSetId
			orderby a.Sort
			select a).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<RuntimeFormula> newEntities = new List<RuntimeFormula>();
		List<RuntimeFormula> oldEntities = new List<RuntimeFormula>();
		List<RuntimeFormulaImportDto> excelDtos = GetExcelDtos(stream, ingredients);
		foreach (RuntimeFormulaImportDto dto in excelDtos)
		{
			RuntimeFormula runtimeFormula = formulas.FirstOrDefault((RuntimeFormula a) => a.Name == dto.Name);
			if (runtimeFormula == null)
			{
				newEntities.Add(await ImportNewFormula(dto, formulaSet).ConfigureAwait(continueOnCapturedContext: false));
			}
			else
			{
				oldEntities.Add(await ImportOldFormula(dto, runtimeFormula, formulaSet).ConfigureAwait(continueOnCapturedContext: false));
			}
		}
		await ((DbContext)(object)_runtimeDbContext).SaveChangesAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		await _dataFormulaService.CreateManyAsync(newEntities).ConfigureAwait(continueOnCapturedContext: false);
		foreach (RuntimeFormula item in oldEntities)
		{
			await _dataFormulaService.UpdateAsync(item).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task<Stream> Export(FormulaSetDto? formulaSet)
	{
		string formulaSetId = ((formulaSet == null) ? string.Empty : formulaSet.Id);
		List<RuntimeFormula> formulas = await (from a in _runtimeDbContext.RuntimeFormulas
			where a.FormulaSetId == formulaSetId
			orderby a.Id
			select a).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<FormulaIngredient> list = await (from a in _configDbContext.FormulaIngredients
			where a.FormulaSetId == formulaSetId
			orderby a.Sort
			select a).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		MemoryStream mem = new MemoryStream();
		XSSFWorkbook xSSFWorkbook = new XSSFWorkbook();
		ISheet sheet = xSSFWorkbook.CreateSheet();
		CreateHeaderRow(sheet, list);
		int num = 0;
		foreach (RuntimeFormula item in formulas)
		{
			IRow row = sheet.CreateRow(++num);
			row.CreateCell(0).SetCellValue(item.Name);
			List<FormulaDynamicFieldModel> dynamicFields = JsonConvert.DeserializeObject<List<FormulaDynamicFieldModel>>(item.DynamicFields);
			int num2 = 0;
			foreach (FormulaIngredient item2 in list)
			{
				string ingredientValue = GetIngredientValue(dynamicFields, item2.Id);
				row.CreateCell(++num2).SetCellValue(ingredientValue);
			}
		}
		xSSFWorkbook.Write(mem, leaveOpen: true);
		mem.Seek(0L, SeekOrigin.Begin);
		await _formulaModuleLogManagerService.AddFormulaModuleLog(FormulaModuleLogType.配方导出, formulaSet.Name, string.Empty, _currentUser.UserAccount).ConfigureAwait(continueOnCapturedContext: false);
		return mem;
	}

	private RuntimeFormula ActionExecutToPreviousDealWith(List<RuntimeFormula> formulaEntities, RuntimeFormula currentEditorFormulaEntity)
	{
		int num = formulaEntities.FindIndex((RuntimeFormula a) => a.Id == currentEditorFormulaEntity.Id);
		if (num > 0)
		{
			return formulaEntities[num - 1];
		}
		throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:IsFirstFormula", Array.Empty<object>()]);
	}

	private RuntimeFormula ActionExecutToNextDealWith(List<RuntimeFormula> formulaEntities, RuntimeFormula currentEditorFormulaEntity)
	{
		int num = formulaEntities.FindIndex((RuntimeFormula a) => a.Id == currentEditorFormulaEntity.Id);
		if (num < formulaEntities.Count - 1)
		{
			return formulaEntities[num + 1];
		}
		throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:IsLastFormula", Array.Empty<object>()]);
	}

	private async Task<(RuntimeFormula? TargetFormulaEntity, FormulaSet FormulaSet)> ActionExecutSwitchByFormulaSetNameDealWith(List<RuntimeFormula> formulaEntities, RuntimeFormula currentEditorFormulaEntity, string param)
	{
		FormulaSet otherFormulaSet = await _configDbContext.FormulaSets.FirstOrDefaultAsync((FormulaSet a) => a.Name == param).ConfigureAwait(continueOnCapturedContext: false);
		if (otherFormulaSet == null)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:ToTargetFormulaSet", Array.Empty<object>()]);
		}
		List<RuntimeFormula> list = await (from a in _runtimeDbContext.RuntimeFormulas
			where a.FormulaSetId == otherFormulaSet.Id
			orderby a.Id
			select a).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (list.Count == 0)
		{
			return (TargetFormulaEntity: null, FormulaSet: otherFormulaSet);
		}
		return (TargetFormulaEntity: list[0], FormulaSet: otherFormulaSet);
	}

	private RuntimeFormula ActionExecutSwitchByFormulaNameDealWith(List<RuntimeFormula> formulaEntities, FormulaSetDto currentEditorFormulaSetEntity, string param)
	{
		return formulaEntities.FirstOrDefault((RuntimeFormula a) => a.FormulaSetId == currentEditorFormulaSetEntity.Id && a.Name == param) ?? throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:ToTargetFormulaNotExist", Array.Empty<object>()]);
	}

	private async Task ActionExecutCreateDealWith(List<RuntimeFormula> formulaEntities, FormulaSetDto currentEditorFormulaSetEntity, string param)
	{
		RuntimeFormulaCreateDto runtimeFormulaCreateDto = new RuntimeFormulaCreateDto();
		runtimeFormulaCreateDto.FormulaSetId = currentEditorFormulaSetEntity.Id;
		runtimeFormulaCreateDto.Name = param;
		await Create(runtimeFormulaCreateDto).ConfigureAwait(continueOnCapturedContext: false);
		if (await _runtimeDbContext.RuntimeFormulas.Where((RuntimeFormula a) => a.FormulaSetId == currentEditorFormulaSetEntity.Id).CountAsync().ConfigureAwait(continueOnCapturedContext: false) == 1)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Formula_CurrentName", param);
			if (dictionary.Count > 0)
			{
				await _determiner.WriteVariableAsync(dictionary, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		await ActionExecut(FormulaActionType.SwitchByFormulaName, param).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task ActionExecutSaveDealWith(RuntimeFormula currentEditorFormulaEntity)
	{
		List<FormulaIngredientDto> formulaIngredients = await _commonService.GetAllFormulaIngredient(currentEditorFormulaEntity.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
		RuntimeFormulaIngredientDto dto = new RuntimeFormulaIngredientDto
		{
			Id = currentEditorFormulaEntity.Id,
			FormulaSetId = formulaIngredients[0].FormulaSetId
		};
		for (int i = 0; i < formulaIngredients.Count; i++)
		{
			RuntimeFormulaIngredientInfoDto formulaIngredientInfo = Mapper.Map<FormulaIngredientDto, RuntimeFormulaIngredientInfoDto>(formulaIngredients[i]);
			string variableName = $"{"Formula_Value"}{i + 1}";
			ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[1] { variableName }).ConfigureAwait(continueOnCapturedContext: false);
			formulaIngredientInfo.Value = ((readWriteResult == null || readWriteResult.Content[variableName]?.Value == null) ? string.Empty : readWriteResult.Content[variableName].Value.ToString());
			dto.FormulaIngredientInfos.Add(formulaIngredientInfo);
		}
		RuntimeFormulaIngredientSaveDto inDto = Mapper.Map<RuntimeFormulaIngredientDto, RuntimeFormulaIngredientSaveDto>(dto);
		await Save(inDto).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task ActionExecutReadDealWith(RuntimeFormula currentEditorFormulaEntity)
	{
		List<FormulaIngredientDto> formulaIngredients = await _commonService.GetAllFormulaIngredient(currentEditorFormulaEntity.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
		if (formulaIngredients.Count == 0)
		{
			throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:NotCreateIngredient", Array.Empty<object>()]);
		}
		List<string> names = formulaIngredients.Select((FormulaIngredientDto x) => x.VariableName).ToList();
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(names).ConfigureAwait(continueOnCapturedContext: false);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		for (int num = 0; num < formulaIngredients.Count; num++)
		{
			dictionary.Add($"{"Formula_Value"}{num + 1}", readWriteResult.Content[formulaIngredients[num].VariableName]?.Value ?? string.Empty);
		}
		if (dictionary.Count > 0)
		{
			await _determiner.WriteVariableAsync(dictionary, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task ActionExecutApplyDealWith(FormulaSetDto currentEditorFormulaSetEntity, RuntimeFormula currentEditorFormulaEntity, string currentEditorFormulaSetName, string currentEditorFormulaName)
	{
		await Apply(currentEditorFormulaEntity.Id).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<bool> SwitchVarify(FormulaSetDto currentEditorFormulaSetEntity, RuntimeFormula currentEditorFormulaEntity, string currentEditorFormulaSetName, string currentEditorFormulaName)
	{
		new Dictionary<string, object>()["Formula_CurrentPosition"] = currentEditorFormulaSetName + "." + currentEditorFormulaName;
		List<FormulaIngredientDto> formulaSetIngredients = await _commonService.GetAllFormulaIngredient(currentEditorFormulaSetEntity.Id).ConfigureAwait(continueOnCapturedContext: false);
		List<string> list = new List<string>();
		for (int i = 0; i < formulaSetIngredients.Count; i++)
		{
			list.Add($"{"Formula_Value"}{i + 1}");
		}
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(list).ConfigureAwait(continueOnCapturedContext: false);
		JsonConvert.DeserializeObject<List<FormulaDynamicFieldModel>>(currentEditorFormulaEntity.DynamicFields);
		List<string> values1 = new List<string>();
		for (int j = 0; j < formulaSetIngredients.Count; j++)
		{
			object obj = readWriteResult.Content[$"{"Formula_Value"}{j + 1}"]?.Value;
			values1.Add((obj == null) ? string.Empty : obj?.ToString());
		}
		RuntimeFormulaIngredientDto runtimeFormulaIngredientDto = await Get(currentEditorFormulaEntity.Id).ConfigureAwait(continueOnCapturedContext: false);
		List<string> list2 = new List<string>();
		foreach (RuntimeFormulaIngredientInfoDto formulaIngredientInfo in runtimeFormulaIngredientDto.FormulaIngredientInfos)
		{
			list2.Add(formulaIngredientInfo.Value);
		}
		string text = string.Join(",", values1);
		string text2 = string.Join(",", list2);
		if (text != text2)
		{
			return false;
		}
		return true;
	}

	private async Task ActionExecutDeleteDealWith(FormulaSetDto currentEditorFormulaSetEntity, string currentEditorFormulaName)
	{
		RuntimeFormula formula = await _runtimeDbContext.RuntimeFormulas.OrderBy((RuntimeFormula a) => a.Id).FirstOrDefaultAsync((RuntimeFormula a) => a.FormulaSetId == currentEditorFormulaSetEntity.Id && a.Name == currentEditorFormulaName).ConfigureAwait(continueOnCapturedContext: false);
		if (!(formula.Name == currentEditorFormulaName))
		{
			await ActionExecut(FormulaActionType.ToFirst, string.Empty).ConfigureAwait(continueOnCapturedContext: false);
			await Delete(formula.Id, isAction: true).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await Delete(formula.Id, isAction: true).ConfigureAwait(continueOnCapturedContext: false);
			formula = await _runtimeDbContext.RuntimeFormulas.OrderBy((RuntimeFormula a) => a.Id).FirstOrDefaultAsync((RuntimeFormula a) => a.FormulaSetId == currentEditorFormulaSetEntity.Id).ConfigureAwait(continueOnCapturedContext: false);
			if (formula != null)
			{
				currentEditorFormulaName = formula.Name;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("Formula_CurrentName", formula.Name);
				if (dictionary.Count > 0)
				{
					await _determiner.WriteVariableAsync(dictionary, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
				}
				await ActionExecut(FormulaActionType.ToFirst, string.Empty).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		if (await _runtimeDbContext.RuntimeFormulas.Where((RuntimeFormula a) => a.FormulaSetId == currentEditorFormulaSetEntity.Id).CountAsync().ConfigureAwait(continueOnCapturedContext: false) == 0)
		{
			Dictionary<string, object?> writeValue = new Dictionary<string, object> { { "Formula_CurrentName", "" } };
			List<FormulaIngredientDto> list = await _commonService.GetAllFormulaIngredient(currentEditorFormulaSetEntity.Id).ConfigureAwait(continueOnCapturedContext: false);
			for (int num = 0; num < list.Count; num++)
			{
				writeValue.Add($"{"Formula_Value"}{num + 1}", "");
			}
			if (writeValue.Count > 0)
			{
				await _determiner.WriteVariableAsync(writeValue, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	private async Task UpdateFormulaName(FormulaSetDto currentEditorFormulaSetEntity, string currentEditorFormulaName, string updateFormulaName)
	{
		if (currentEditorFormulaName == updateFormulaName)
		{
			return;
		}
		RuntimeFormula formula = await _runtimeDbContext.RuntimeFormulas.FirstOrDefaultAsync((RuntimeFormula a) => a.FormulaSetId == currentEditorFormulaSetEntity.Id && a.Name == currentEditorFormulaName).ConfigureAwait(continueOnCapturedContext: false);
		if (formula != null)
		{
			if (await _runtimeDbContext.RuntimeFormulas.AnyAsync((RuntimeFormula a) => a.FormulaSetId == currentEditorFormulaSetEntity.Id && a.Name == updateFormulaName).ConfigureAwait(continueOnCapturedContext: false))
			{
				throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:NameExists", Array.Empty<object>()]);
			}
			formula.Name = updateFormulaName;
			((DbContext)(object)_runtimeDbContext).Update(formula);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Formula_CurrentName", updateFormulaName ?? "");
			if (dictionary.Count > 0)
			{
				await _determiner.WriteVariableAsync(dictionary, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
			}
			await ((DbContext)(object)_runtimeDbContext).SaveChangesAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
			await _dataFormulaService.UpdateAsync(formula).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task<bool> IsCurrentFormula(RuntimeFormula runtimeFormula)
	{
		_ = 1;
		try
		{
			FormulaSet formulaSet = await _configDbContext.FormulaSets.FindAsync(runtimeFormula.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
			if (formulaSet == null)
			{
				return false;
			}
			ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[2] { "Formula_CurrentTemplateName", "Formula_CurrentName" }).ConfigureAwait(continueOnCapturedContext: false);
			string text = ((readWriteResult == null || readWriteResult.Content["Formula_CurrentTemplateName"]?.Value == null) ? string.Empty : readWriteResult.Content["Formula_CurrentTemplateName"].Value.ToString());
			if (formulaSet.Name != text)
			{
				return false;
			}
			string text2 = ((readWriteResult == null || readWriteResult.Content["Formula_CurrentName"]?.Value == null) ? string.Empty : readWriteResult.Content["Formula_CurrentName"].Value.ToString());
			if (runtimeFormula.Name != text2)
			{
				return false;
			}
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "IsCurrentFormula");
			return false;
		}
		return true;
	}

	private async Task<bool> IsCurrentFormulaSet(RuntimeFormula runtimeFormula)
	{
		_ = 1;
		try
		{
			FormulaSet formulaSet = await _configDbContext.FormulaSets.FindAsync(runtimeFormula.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
			if (formulaSet == null)
			{
				return false;
			}
			ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[2] { "Formula_CurrentTemplateName", "Formula_CurrentName" }).ConfigureAwait(continueOnCapturedContext: false);
			string text = ((readWriteResult == null || readWriteResult.Content["Formula_CurrentTemplateName"]?.Value == null) ? string.Empty : readWriteResult.Content["Formula_CurrentTemplateName"].Value.ToString());
			if (formulaSet.Name != text)
			{
				return false;
			}
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "IsCurrentFormulaSet");
			return false;
		}
		return true;
	}

	private void CreateHeaderRow(ISheet sheet, List<FormulaIngredient> ingredients)
	{
		IRow row = sheet.CreateRow(0);
		int num = 0;
		row.CreateCell(num).SetCellValue("配方名称");
		foreach (FormulaIngredient ingredient in ingredients)
		{
			row.CreateCell(++num).SetCellValue(ingredient.Name);
		}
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

	private List<string> GetHeaderNames(ISheet sheet)
	{
		IRow row = sheet.GetRow(0);
		List<string> list = new List<string>();
		for (int i = 0; i < row.LastCellNum; i++)
		{
			string text = row.GetCell(i)?.StringCellValue;
			if (!string.IsNullOrWhiteSpace(text))
			{
				list.Add(text);
			}
		}
		return list;
	}

	private int GetColumnIndex(List<string> headers, string name)
	{
		try
		{
			return headers.FindIndex((string a) => a == name);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	private List<RuntimeFormulaImportDto> GetExcelDtos(Stream stream, List<FormulaIngredient> ingredients)
	{
		ISheet sheetAt = new XSSFWorkbook(stream).GetSheetAt(0);
		List<string> headerNames = GetHeaderNames(sheetAt);
		List<RuntimeFormulaImportDto> list = new List<RuntimeFormulaImportDto>();
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 1; i < sheetAt.LastRowNum + 1; i++)
		{
			RuntimeFormulaImportDto runtimeFormulaImportDto = new RuntimeFormulaImportDto();
			list.Add(runtimeFormulaImportDto);
			IRow row = sheetAt.GetRow(i);
			string text = (runtimeFormulaImportDto.Name = row.GetCell(0)?.ToString());
			if (!hashSet.Add(text))
			{
				throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:NameDuplication", new object[1] { text }]);
			}
			foreach (FormulaIngredient ingredient in ingredients)
			{
				int columnIndex = GetColumnIndex(headerNames, ingredient.Name);
				if (columnIndex <= 0)
				{
					throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:IsNullOrWhiteSpace", new object[1] { ingredient.Name }]);
				}
				string text3 = row.GetCell(columnIndex)?.ToString() ?? string.Empty;
				if (string.IsNullOrWhiteSpace(text3))
				{
					throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:IsNullOrWhiteSpace", new object[1] { ingredient.Name }]);
				}
				if (!string.IsNullOrWhiteSpace(ingredient.MaxValue) && double.TryParse(ingredient.MaxValue, out var result) && double.TryParse(text3, out var result2) && result2 > result)
				{
					throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:ValueOutOfBounds", new object[3] { ingredient.Name, ingredient.MinValue, ingredient.MaxValue }]);
				}
				if (!string.IsNullOrWhiteSpace(ingredient.MinValue) && double.TryParse(ingredient.MinValue, out var result3) && double.TryParse(text3, out var result4) && result4 < result3)
				{
					throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:ValueOutOfBounds", new object[3] { ingredient.Name, ingredient.MinValue, ingredient.MaxValue }]);
				}
				FormulaDynamicFieldImportDto item = new FormulaDynamicFieldImportDto
				{
					Key = ingredient.Id,
					Value = text3,
					Name = ingredient.Name
				};
				runtimeFormulaImportDto.DynamicFields.Add(item);
			}
		}
		return list;
	}

	private async Task<RuntimeFormula> ImportNewFormula(RuntimeFormulaImportDto dto, FormulaSetDto formulaSet)
	{
		RuntimeFormula entity = new RuntimeFormula
		{
			Id = 0L,
			Name = dto.Name,
			DynamicFields = JsonConvert.SerializeObject(dto.DynamicFields),
			FormulaSetId = formulaSet.Id,
			UpdaterId = (_currentUser?.UserId ?? string.Empty)
		};
		await _runtimeDbContext.RuntimeFormulas.AddAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		await AddFormulaModuleLog(FormulaModuleLogType.配方新增, formulaSet.Name, entity.Name).ConfigureAwait(continueOnCapturedContext: false);
		return entity;
	}

	private async Task<RuntimeFormula> ImportOldFormula(RuntimeFormulaImportDto dto, RuntimeFormula oldEntity, FormulaSetDto formulaSet)
	{
		RuntimeFormulaIngredientDto oldInfo = await Get(oldEntity).ConfigureAwait(continueOnCapturedContext: false);
		oldEntity.Name = dto.Name;
		oldEntity.DynamicFields = JsonConvert.SerializeObject(dto.DynamicFields);
		oldEntity.UpdaterId = _currentUser?.UserId ?? string.Empty;
		_runtimeDbContext.RuntimeFormulas.Update(oldEntity);
		RuntimeFormulaIngredientSaveDto runtimeFormulaIngredientSaveDto = new RuntimeFormulaIngredientSaveDto();
		runtimeFormulaIngredientSaveDto.FormulaIngredientInfos = dto.DynamicFields.Select((FormulaDynamicFieldImportDto d) => new RuntimeFormulaIngredientInfoDto
		{
			FormulaIngredientId = d.Key,
			Name = d.Name,
			Value = d.Value
		}).ToList();
		await AddModuleLogForIngredienModify(formulaSet.Name, dto.Name, oldInfo, runtimeFormulaIngredientSaveDto).ConfigureAwait(continueOnCapturedContext: false);
		return oldEntity;
	}
}
