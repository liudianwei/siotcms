using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.RuntimeDb.Models.Enums;
using CMS.Unit.Formula.Models.Enums;
using CMS.Unit.Log.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Formula.Services;

public class FormulaModuleLogManagerService
{
	private readonly IServiceProvider _serviceProvider;

	private readonly ILogger _logger;

	public FormulaModuleLogManagerService(ILogger<FormulaModuleLogManagerService> logger, IServiceProvider serviceProvider)
	{
		_serviceProvider = serviceProvider;
		_logger = logger;
	}

	public async Task AddFormulaModuleLog(FormulaModuleLogType formulaModuleLogType, string formulaSetName, string formulaName, string userAccount, List<(string IngredientName, string OldValue, string NewValue)>? ingredientChangeValues = null)
	{
		await Task.CompletedTask.ConfigureAwait(continueOnCapturedContext: false);
		Task.Run(async () =>
		{
			try
			{
				List<ModuleLogDynamicParam> list = new List<ModuleLogDynamicParam>();
				string key = string.Empty;
				LogType type = LogType.Add;
				if (formulaModuleLogType == FormulaModuleLogType.配方新增)
				{
					key = "Formula:LogManagement:Add";
					type = LogType.Add;
				}
				else if (formulaModuleLogType == FormulaModuleLogType.配方删除)
				{
					key = "Formula:LogManagement:Delete";
					type = LogType.Delete;
				}
				else if (formulaModuleLogType == FormulaModuleLogType.配方应用)
				{
					key = "Formula:LogManagement:Apply";
					type = LogType.Apply;
				}
				else if (formulaModuleLogType == FormulaModuleLogType.配方更新)
				{
					key = "Formula:LogManagement:UpdateIngredientName";
					type = LogType.Modify;
				}
				else if (formulaModuleLogType == FormulaModuleLogType.配方副本)
				{
					key = "Formula:LogManagement:Copy";
					type = LogType.Add;
				}
				else if (formulaModuleLogType == FormulaModuleLogType.配方导入)
				{
					key = "Formula:LogManagement:Import";
					type = LogType.Import;
				}
				else if (formulaModuleLogType == FormulaModuleLogType.配方导出)
				{
					key = "Formula:LogManagement:Export";
					type = LogType.Export;
				}
				if (formulaModuleLogType == FormulaModuleLogType.配方更新)
				{
					if (ingredientChangeValues != null)
					{
						string text = "【" + formulaName + "】：";
						List<string> list2 = new List<string>();
						foreach (var ingredientChangeValue in ingredientChangeValues)
						{
							list2.Add($"[{ingredientChangeValue.IngredientName}]{ingredientChangeValue.OldValue}修改为{ingredientChangeValue.NewValue}");
						}
						text += string.Join("，", list2);
						ModuleLogDynamicParam item = new ModuleLogDynamicParam
						{
							Key = key,
							KeyArgs = new string[1] { text ?? "" }
						};
						list.Add(item);
					}
				}
				else if (formulaModuleLogType == FormulaModuleLogType.配方导入 || formulaModuleLogType == FormulaModuleLogType.配方导出)
				{
					ModuleLogDynamicParam item2 = new ModuleLogDynamicParam
					{
						Key = key
					};
					list.Add(item2);
				}
				else
				{
					ModuleLogDynamicParam item3 = new ModuleLogDynamicParam
					{
						Key = key,
						KeyArgs = new string[1] { formulaName ?? "" }
					};
					list.Add(item3);
				}
				ModuleLogAddDTO moduleLogAddDTO = new ModuleLogAddDTO
				{
					RecordTime = DateTime.Now,
					UserName = userAccount,
					ModuleKey = "ModuleKey:formulaLog",
					Target = formulaSetName,
					Type = type,
					DynamicParamList = new List<ModuleLogDynamicParam>()
				};
				moduleLogAddDTO.DynamicParamList.AddRange(list);
				using IServiceScope scope = _serviceProvider.CreateScope();
				await scope.ServiceProvider.GetRequiredService<IMediator>().Send(new ModuleLogAddRequest(moduleLogAddDTO)).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				_logger.LogError("写入配方模块日志出现异常，详细信息：" + ex.Message);
			}
		});
	}
}
