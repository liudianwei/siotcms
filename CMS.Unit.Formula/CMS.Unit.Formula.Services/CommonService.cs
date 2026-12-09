using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.ConfigDb;
using CMS.Framework.AspNetCore.Users;
using CMS.Framework.Exceptions;
using CMS.RuntimeDB;
using CMS.RuntimeDb.Models.Entities.Formulas;
using CMS.Unit.Formula.Helpers;
using CMS.Unit.Formula.Models.Dtos.Projects;
using CMS.Unit.Formula.Models.Entities.Projects;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Abstractions;
using ExpressMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Formula.Services;

public class CommonService
{
	private readonly ILogger _logger;

	private readonly ConfigDbContext _configDbContext;

	private readonly IVariableQueryService _variableQueryService;

	private readonly IVariableConfigService _variableConfigService;

	private readonly ILanguageRoot _languageRoot;

	private readonly ICurrentUser _currentUser;

	private readonly RuntimeDbContext _runtimeDbContext;

	private readonly IVariableTypeDeterminer _determiner;

	public CommonService(ILogger<ProjectFormulaSetService> logger, ConfigDbContext configDbContext, IVariableQueryService variableQueryService, IVariableConfigService variableConfigService, ILanguageRoot languageRoot, ICurrentUser currentUser, RuntimeDbContext runtimeDbContext, IVariableTypeDeterminer determiner)
	{
		_configDbContext = configDbContext;
		_logger = logger;
		_variableQueryService = variableQueryService;
		_variableConfigService = variableConfigService;
		_languageRoot = languageRoot;
		_currentUser = currentUser;
		_runtimeDbContext = runtimeDbContext;
		_determiner = determiner;
	}

	public async Task<FormulaSetDto> Get(string id)
	{
		return Mapper.Map<FormulaSet, FormulaSetDto>((await _configDbContext.FormulaSets.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false)) ?? throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:TatgetNotExist", Array.Empty<object>()]));
	}

	public async Task<List<CMS.Unit.Formula.Models.Entities.Projects.Formula>> GetAllFormula()
	{
		return await _configDbContext.Formulas.ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<List<FormulaIngredientDto>> GetAllFormulaIngredient(string id)
	{
		return Mapper.Map<List<FormulaIngredient>, List<FormulaIngredientDto>>(await (from a in _configDbContext.FormulaIngredients
			where a.FormulaSetId == id
			orderby a.Sort
			select a).ToListAsync().ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<List<FormulaSetDto>> GetAll(string? filter)
	{
		return Mapper.Map<List<FormulaSet>, List<FormulaSetDto>>(await (from b in _configDbContext.FormulaSets.WhereIf(!string.IsNullOrEmpty(filter), (FormulaSet a) => EF.Functions.Like(a.Name, $"%{filter}%"))
			orderby b.UpdateTime
			select b).ToListAsync().ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<FormulaSetDto> GetByName(string name)
	{
		return Mapper.Map<FormulaSet, FormulaSetDto>((await _configDbContext.FormulaSets.FirstOrDefaultAsync((FormulaSet a) => a.Name == name).ConfigureAwait(continueOnCapturedContext: false)) ?? throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:TatgetNotExist", Array.Empty<object>()]));
	}

	public async Task<FormulaSetDto> GetById(string id)
	{
		return Mapper.Map<FormulaSet, FormulaSetDto>((await _configDbContext.FormulaSets.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false)) ?? throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:TatgetNotExist", Array.Empty<object>()]));
	}

	public async Task<long> GetIngredientGroupMaxCount()
	{
		long maxCount = 0L;
		if (await _configDbContext.FormulaIngredients.FirstOrDefaultAsync().ConfigureAwait(continueOnCapturedContext: false) != null)
		{
			maxCount = (await (from a in _configDbContext.FormulaIngredients
				group a by a.FormulaSetId into a
				select new
				{
					Key = a.Key,
					Count = a.Count()
				}).ToListAsync().ConfigureAwait(continueOnCapturedContext: false)).Select(a => a.Count).Max();
		}
		return maxCount;
	}

	public async Task RefreshCurrentEditorFormulaSetVariable(string oldValue, string newValue)
	{
		_ = 1;
		try
		{
			ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[1] { "Formula_CurrentTemplateName" }).ConfigureAwait(continueOnCapturedContext: false);
			if (readWriteResult == null || readWriteResult.Code != ReadWriteCodeResult.Success)
			{
				throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaSetVareiableReadFail", Array.Empty<object>()]);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string text = readWriteResult.Content["Formula_CurrentTemplateName"].Value.ToString();
			if (oldValue == text)
			{
				dictionary.Add("Formula_CurrentTemplateName", newValue);
			}
			await _determiner.WriteVariableAsync(dictionary, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			_logger.LogError("刷新当前编辑配方集变量失败，详细信息：" + ex.ToString());
		}
	}

	public async Task RefreshCurrentEditingFormulaVariable(string oldValue, string newValue)
	{
		_ = 1;
		try
		{
			ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[1] { "Formula_CurrentName" }).ConfigureAwait(continueOnCapturedContext: false);
			if (readWriteResult == null || readWriteResult.Code != ReadWriteCodeResult.Success)
			{
				throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaSetVareiableReadFail", Array.Empty<object>()]);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string text = readWriteResult.Content["Formula_CurrentName"].Value.ToString();
			if (oldValue == text)
			{
				dictionary.Add("Formula_CurrentName", newValue);
			}
			await _determiner.WriteVariableAsync(dictionary, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			_logger.LogError("刷新当前编辑配方集变量失败，详细信息：" + ex.ToString());
		}
	}

	public async Task RefreshCurrentApplyFormulaSetVariable(string oldValue, string newValue)
	{
		_ = 1;
		try
		{
			ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[1] { "Formula_CurrentPosition" }).ConfigureAwait(continueOnCapturedContext: false);
			if (readWriteResult == null || readWriteResult.Code != ReadWriteCodeResult.Success)
			{
				throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaSetVareiableReadFail", Array.Empty<object>()]);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string text = readWriteResult.Content["Formula_CurrentPosition"].Value.ToString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				string[] array = text.Split('.');
				if (oldValue == array[0])
				{
					dictionary.Add("Formula_CurrentPosition", newValue + "." + array[1]);
				}
				await _determiner.WriteVariableAsync(dictionary, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError("刷新当前应用配方变量失败，详细信息：" + ex.ToString());
		}
	}

	public async Task RefreshCurrentApplyFormulaVariable(long id, string oldValue, string newValue)
	{
		_ = 5;
		try
		{
			FormulaSetDto formulaSet = await Get((await _runtimeDbContext.RuntimeFormulas.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false)).FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
			ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _determiner.ReadVariableAsync(new string[1] { "Formula_CurrentPosition" }).ConfigureAwait(continueOnCapturedContext: false);
			if (readWriteResult == null || readWriteResult.Code != ReadWriteCodeResult.Success)
			{
				throw new CMSArgumentException(_languageRoot["Formula:ParameterValidation:CurrentEditorFormulaSetVareiableReadFail", Array.Empty<object>()]);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string text = readWriteResult.Content["Formula_CurrentPosition"].Value.ToString();
			if (formulaSet.Name + "." + oldValue == text)
			{
				string applyName = formulaSet.Name + "." + newValue;
				dictionary.Add("Formula_CurrentPosition", applyName);
				await _determiner.WriteVariableAsync(dictionary, Guid.NewGuid(), null, force: true).ConfigureAwait(continueOnCapturedContext: false);
				RuntimeFormulaApplyRecord entity = new RuntimeFormulaApplyRecord
				{
					FormulaId = id,
					FormulaName = applyName
				};
				await ((DbContext)(object)_runtimeDbContext).AddAsync(entity, default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
				await ((DbContext)(object)_runtimeDbContext).SaveChangesAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError("刷新当前应用配方变量失败，详细信息：" + ex.ToString());
		}
	}
}
