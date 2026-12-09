using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;

namespace CMS.Unit.Variable;

public class ConfigVariableReferenceWorker : IVariableReferenceWorker
{
	private const string 变量模块 = "变量模块";

	private static string 映射变量 = VariableTypeConverter.ToString(VariableType.Mapping);

	private static string 逻辑变量 = VariableTypeConverter.ToString(VariableType.Expression);

	private readonly IVarTagRepository _varTagRepository;

	private readonly IVarTunnelRepository _varTunnelRepository;

	public ConfigVariableReferenceWorker(IVarTagRepository varTagRepository, IVarTunnelRepository varTunnelRepository)
	{
		_varTagRepository = varTagRepository ?? throw new ArgumentNullException("varTagRepository");
		_varTunnelRepository = varTunnelRepository ?? throw new ArgumentNullException("varTunnelRepository");
	}

	public string GetModuleName()
	{
		return "变量模块";
	}

	public List<string> GetReferenceTypeList()
	{
		return new List<string> { 映射变量, 逻辑变量 };
	}

	public async Task<List<VariableReferenceRecord>> FindVariableReference(List<string> variablenNames)
	{
		List<VariableReferenceRecord> result = new List<VariableReferenceRecord>();
		(await _varTunnelRepository.SearchAsync((VarTunnel x) => (int)x.Type == 5)).ToList().ForEach((VarTunnel tunnel) =>
		{
			_varTagRepository.Search((VarTag x) => x.TunnelId == tunnel.Id).ToList().ForEach((VarTag tag) =>
			{
				if (tag.Config.HasValue)
				{
					MappingVariableConfig tagConfig = tag.Config.Value.Deserialize<MappingVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
					variablenNames.ForEach((string variablenName) =>
					{
						if (!string.IsNullOrWhiteSpace(tagConfig.MappingVariable) && tagConfig.MappingVariable == variablenName)
						{
							result.Add(new VariableReferenceRecord
							{
								Key = variablenName,
								ModuleName = "变量模块",
								GroupName = tunnel.Name,
								Type = 映射变量,
								LocationDescription = tag.Name
							});
						}
					});
				}
			});
		});
		(await _varTunnelRepository.SearchAsync((VarTunnel x) => (int)x.Type == 4)).ToList().ForEach((VarTunnel tunnel) =>
		{
			_varTagRepository.Search((VarTag x) => x.TunnelId == tunnel.Id).ToList().ForEach((VarTag tag) =>
			{
				if (tag.Config.HasValue)
				{
					ExpressionVariableConfig tagConfig = tag.Config.Value.Deserialize<ExpressionVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
					variablenNames.ForEach((string variablenName) =>
					{
						if (!string.IsNullOrWhiteSpace(tagConfig.Expression) && tagConfig.Expression.Contains(variablenName))
						{
							result.Add(new VariableReferenceRecord
							{
								Key = variablenName,
								ModuleName = "变量模块",
								GroupName = tunnel.Name,
								Type = 逻辑变量,
								LocationDescription = tag.Name
							});
						}
					});
				}
			});
		});
		return result;
	}

	public async Task RedirectVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		List<VarTag> updateTags = new List<VarTag>();
		_varTagRepository.Search((VarTag x) => (int)x.Type == 5).ToList().ForEach((VarTag tag) =>
		{
			if (!tag.Config.HasValue)
			{
				return;
			}
			MappingVariableConfig mappingVariableConfig = tag.Config.Value.Deserialize<MappingVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
			foreach (KeyValuePair<string, string> variablenNamePair in variablenNamePairs)
			{
				if (!string.IsNullOrWhiteSpace(mappingVariableConfig.MappingVariable) && mappingVariableConfig.MappingVariable == variablenNamePair.Key)
				{
					mappingVariableConfig.MappingVariable = variablenNamePair.Value;
					tag.Config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(mappingVariableConfig, VariableConsts.VariableConfigSerializerOptions));
					updateTags.Add(tag);
				}
			}
		});
		_varTagRepository.Search((VarTag x) => (int)x.Type == 4).ToList().ForEach((VarTag tag) =>
		{
			if (!tag.Config.HasValue)
			{
				return;
			}
			ExpressionVariableConfig expressionVariableConfig = tag.Config.Value.Deserialize<ExpressionVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
			foreach (KeyValuePair<string, string> variablenNamePair2 in variablenNamePairs)
			{
				if (!string.IsNullOrWhiteSpace(expressionVariableConfig.Expression) && expressionVariableConfig.Expression.Contains(variablenNamePair2.Key))
				{
					expressionVariableConfig.Expression = expressionVariableConfig.Expression.Replace(variablenNamePair2.Key, variablenNamePair2.Value);
					tag.Config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(expressionVariableConfig, VariableConsts.VariableConfigSerializerOptions));
					updateTags.Add(tag);
				}
			}
		});
		if (updateTags.Count > 0)
		{
			await _varTagRepository.UpdateRangeAsync(updateTags);
		}
	}
}
