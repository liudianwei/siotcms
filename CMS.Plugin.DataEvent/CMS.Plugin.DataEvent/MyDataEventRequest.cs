using System.Threading.Tasks;
using CMS.Framework.DataPipline.Builder;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.DataEvent;

namespace CMS.Plugin.DataEvent;

public class MyDataEventRequest : DataEventRequest
{
	public string? Expression { get; set; }

	public ConditionDetail ConditionDetail { get; set; }

	public override EventIdentity Id { get; }

	public MyDataEventRequest(EventIdentity id, DataPipelineFactory factory, DataPipelineBuilder local)
		: base(factory, local)
	{
		Id = id;
	}

	public MyDataEventRequest(EventIdentity id, DataPipelineFactory factory, DataPipelineBuilder local, DataPipelineBuilderBase? parent)
		: base(factory, local, parent)
	{
		Id = id;
	}

	protected override bool IsNoPool()
	{
		return true;
	}

	protected override Task<DataProcessingUnitBuilder> ConfigPipelineAsync(DataSourceBuilder builder)
	{
		return Task.FromResult(DataEventPiplineHelper.AddExpressionListen(builder, Expression, ConditionDetail).AddProcessingUnit().WithConfig(new SendToClientEventDataUnitConfig
		{
			Identity = Id
		}));
	}

	protected override Task<DataPoolBuilder> ConfigPoolAsync(DataPoolBuilder builder)
	{
		return Task.FromResult(builder);
	}
}
