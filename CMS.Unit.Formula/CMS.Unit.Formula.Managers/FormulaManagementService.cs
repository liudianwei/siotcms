using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.Formula.Abstractions.IServices;
using CMS.Unit.Formula.Models.Consts;
using CMS.Unit.Formula.Models.Dtos.Projects;
using CMS.Unit.Formula.Models.Dtos.Runtimes;
using CMS.Unit.Formula.Services;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Formula.Managers;

public class FormulaManagementService : IFormulaManagementService
{
	private readonly IServiceProvider _serviceProvider;

	private readonly IVariableDataCache _variableDataCache;

	private readonly ILogger _logger;

	private readonly ClientInfoService _clientInfoService;

	private readonly IVariableTypeDeterminer _typeDeterminer;

	private IDictionary<string, bool> ClientInits = new Dictionary<string, bool>();

	private bool variableServiceIsStarted;

	private bool isFirstServiceIsStarted = true;

	private IDisposable? _currentFormulaChanel;

	private static readonly object lockObject = new object();

	public FormulaManagementService(IServiceProvider serviceProvider, IVariableDataCache variableDataCache, ILogger<FormulaManagementService> logger, ClientInfoService clientInfoService, IVariableTypeDeterminer typeDeterminer)
	{
		_serviceProvider = serviceProvider;
		_variableDataCache = variableDataCache;
		_logger = logger;
		_clientInfoService = clientInfoService;
		_typeDeterminer = typeDeterminer;
	}

	public async Task Upgrade(IServiceProvider serviceProvider)
	{
		try
		{
			IVariableConfigService requiredService = serviceProvider.GetRequiredService<IVariableConfigService>();
			IVariableQueryService requiredService2 = serviceProvider.GetRequiredService<IVariableQueryService>();
			List<string> list = PluginConsts.SystemVariables.Keys.ToList();
			List<VarTag> result = requiredService2.FindTagByNamesAsync(list).Result;
			List<VarTag> list2 = new List<VarTag>();
			foreach (string item in list)
			{
				if (result.FirstOrDefault((VarTag a) => a.Name == item) == null && !(item == "Formula_Value"))
				{
					VariableScopeType scopeType = VariableScopeType.Client;
					if (item == "Formula_CurrentPosition")
					{
						scopeType = VariableScopeType.Server;
					}
					VariableInfo systemTag = VariableConsts.GetSystemTag(0, item, VariableDataType.String, PluginConsts.SystemVariables[item], scopeType, ReadWriteMode.Read);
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
			}
			if (list2.Count > 0)
			{
				await requiredService.AddTagsAsync(list2.ToArray()).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError("基座配方服务初始化失败：" + ex.ToString());
		}
	}

	public async Task InitClientService(IServiceProvider serviceProvider)
	{
		_clientInfoService.ClientChanged += ClientInfoService_ClientChanged;
	}

	private void ClientInfoService_ClientChanged(object? sender, ClientChangedEventArgs e)
	{
		Task.Run(async () =>
		{
			_ = 3;
			try
			{
				while (true)
				{
					await Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
					lock (lockObject)
					{
						if (variableServiceIsStarted)
						{
							if (ClientInits.Keys.Contains(e.Info.Id) && ClientInits[e.Info.Id])
							{
								break;
							}
							if (ClientInits.Keys.Contains(e.Info.Id))
							{
								ClientInits[e.Info.Id] = true;
							}
							else
							{
								ClientInits.Add(e.Info.Id, value: true);
							}
							goto IL_0185;
						}
					}
					continue;
					IL_0185:
					await LoadTemplateFormulaToRuntimeFormula(_serviceProvider).ConfigureAwait(continueOnCapturedContext: false);
					IVariableDataCache clientDataCache = _typeDeterminer.CachePool.GetDataCache(e.Info.Id);
					Dictionary<string, object> keyValues = await ClientVariableSetEmptyValue().ConfigureAwait(continueOnCapturedContext: false);
					RaiseTagChanged(clientDataCache, keyValues);
					Dictionary<string, object> keyValues2 = await GetNeedResetClientVariable().ConfigureAwait(continueOnCapturedContext: false);
					RaiseTagChanged(clientDataCache, keyValues2);
				}
			}
			catch (Exception ex)
			{
				_logger.LogError("客户端连接初始化客户变量失败，详细信息：" + ex.ToString());
			}
		});
	}

	private void RaiseTagChanged(IVariableDataCache dataCache, Dictionary<string, object?> keyValues)
	{
		IVariableAdapter systemAdapter = _typeDeterminer.GetAdapterByName("system");
		if (systemAdapter != null)
		{
			List<TagValueChanged> source = keyValues.Select((KeyValuePair<string, object> x) => new TagValueChanged(x.Key, null, GetVariableValue(systemAdapter.GetTag(x.Key), x.Value))).ToList();
			dataCache.WriteAndNotify(source.ToDictionary((TagValueChanged x) => x.Name, (TagValueChanged x) => x.New), systemAdapter, DateTime.Now);
		}
	}

	private IVariableValue GetVariableValue(VariableInfo? variableInfo, object? value)
	{
		return new VariableValue
		{
			Value = value,
			DataQuality = DataQuality.Good,
			UpdateTime = DateTime.Now,
			Tag = variableInfo,
			Mode = ReadWriteMode.Read
		};
	}

	private async Task RefreshClientVariable()
	{
		Dictionary<string, object?> writeValues1 = await ClientVariableSetEmptyValue().ConfigureAwait(continueOnCapturedContext: false);
		Dictionary<string, object> keyValues = await GetNeedResetClientVariable().ConfigureAwait(continueOnCapturedContext: false);
		ClientInfo[] allClientInfo = _clientInfoService.GetAllClientInfo();
		foreach (ClientInfo clientInfo in allClientInfo)
		{
			IVariableDataCache dataCache = _typeDeterminer.CachePool.GetDataCache(clientInfo.Id);
			RaiseTagChanged(dataCache, writeValues1);
			RaiseTagChanged(dataCache, keyValues);
		}
	}

	private async Task<Dictionary<string, object?>> GetNeedResetClientVariable()
	{
		using IServiceScope scope = _serviceProvider.CreateScope();
		Dictionary<string, object?> writeValues = new Dictionary<string, object>();
		IProjectFormulaSetService projectFormulaSetService = scope.ServiceProvider.GetRequiredService<IProjectFormulaSetService>();
		IRuntimeFormulaService runtimeFormulaService = scope.ServiceProvider.GetRequiredService<IRuntimeFormulaService>();
		List<FormulaSetDto> list = await projectFormulaSetService.GetAll(string.Empty).ConfigureAwait(continueOnCapturedContext: false);
		if (list.Count == 0)
		{
			return writeValues;
		}
		FormulaSetDto formulaSetDto = list[0];
		writeValues.Add("Formula_CurrentTemplateName", formulaSetDto.Name);
		List<RuntimeFormulaNameDto> list2 = await runtimeFormulaService.GetAllFormulaName(formulaSetDto.Id, string.Empty).ConfigureAwait(continueOnCapturedContext: false);
		if (list2.Count > 0)
		{
			RuntimeFormulaNameDto formula = list2[0];
			if (list2.Count != 0)
			{
				writeValues.Add("Formula_CurrentName", formula.Name);
			}
			RuntimeFormulaIngredientDto runtimeFormulaIngredient = await runtimeFormulaService.Get(formula.Id).ConfigureAwait(continueOnCapturedContext: false);
			List<FormulaIngredientDto> formulaIngredients = await projectFormulaSetService.GetAllFormulaIngredient(formula.FormulaSetId).ConfigureAwait(continueOnCapturedContext: false);
			int i;
			for (i = 0; i < formulaIngredients.Count; i++)
			{
				RuntimeFormulaIngredientInfoDto runtimeFormulaIngredientInfoDto = runtimeFormulaIngredient.FormulaIngredientInfos.FirstOrDefault((RuntimeFormulaIngredientInfoDto a) => a.FormulaIngredientId == formulaIngredients[i].FormulaIngredientId);
				if (runtimeFormulaIngredientInfoDto != null)
				{
					writeValues.Add($"{"Formula_Value"}{i + 1}", runtimeFormulaIngredientInfoDto.Value);
				}
			}
		}
		return writeValues;
	}

	private async Task<Dictionary<string, object?>> ClientVariableSetEmptyValue()
	{
		using IServiceScope scope = _serviceProvider.CreateScope();
		CommonService requiredService = scope.ServiceProvider.GetRequiredService<CommonService>();
		Dictionary<string, object?> writeValues = new Dictionary<string, object>
		{
			{ "Formula_CurrentTemplateName", "" },
			{ "Formula_CurrentName", "" }
		};
		long num = await requiredService.GetIngredientGroupMaxCount().ConfigureAwait(continueOnCapturedContext: false);
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				writeValues.Add($"{"Formula_Value"}{i + 1}", "");
			}
		}
		return writeValues;
	}

	public async Task SetInitCurrentEditFormula(IServiceProvider serviceProvider)
	{
		using IServiceScope scope = serviceProvider.CreateScope();
		await scope.ServiceProvider.GetRequiredService<IRuntimeFormulaService>().SetInitCurrentApplyFormulaVariable().ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task RegisterHandlers(IServiceProvider serviceProvider)
	{
		try
		{
			if (isFirstServiceIsStarted)
			{
				isFirstServiceIsStarted = false;
			}
			else
			{
				LoadTemplateFormulaToRuntimeFormula(_serviceProvider).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter().GetResult();
				RefreshClientVariable().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter().GetResult();
			}
			variableServiceIsStarted = true;
			RegisterCurrentFormulaListener();
			SetInitCurrentEditFormula(serviceProvider).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter().GetResult();
		}
		catch (Exception ex)
		{
			_logger.LogError("设置初始的当前编辑配方失败，详细信息：" + ex.ToString());
		}
	}

	public async Task UnRegisterHandlers(IServiceProvider serviceProvider)
	{
		variableServiceIsStarted = false;
		UnRegisterCurrentFormulaListener();
	}

	private async Task LoadTemplateFormulaToRuntimeFormula(IServiceProvider serviceProvider)
	{
		using IServiceScope scope = serviceProvider.CreateScope();
		await scope.ServiceProvider.GetRequiredService<IRuntimeFormulaService>().LoadTemplateFormula().ConfigureAwait(continueOnCapturedContext: false);
	}

	private void RegisterCurrentFormulaListener()
	{
		CurrentFormulaListener service = _serviceProvider.GetService<CurrentFormulaListener>();
		_currentFormulaChanel = _typeDeterminer.Cache.CreateChannel("CurrentFormula", service);
		_logger.LogInformation("已成功注册当前应用配方监听器");
	}

	private void UnRegisterCurrentFormulaListener()
	{
		_currentFormulaChanel?.Dispose();
		_logger.LogInformation("已成功注销当前应用配方监听器");
	}
}
