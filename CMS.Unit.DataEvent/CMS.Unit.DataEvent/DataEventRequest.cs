using System.Threading.Tasks;
using Ao.ObjectDesign.Message;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Builder;

namespace CMS.Unit.DataEvent;

public abstract class DataEventRequest : DefaultDataEventRequest<EventIdentity, DataPipeline>
{
	public DataPipelineFactory Factory { get; }

	public DataPipelineBuilder Local { get; }

	public DataPipelineBuilderBase? Parent { get; }

	protected DataEventRequest(DataPipelineFactory factory, DataPipelineBuilder local)
		: this(factory, local, null)
	{
	}

	protected DataEventRequest(DataPipelineFactory factory, DataPipelineBuilder local, DataPipelineBuilderBase? parent)
	{
		Factory = factory;
		Local = local;
		Parent = parent;
	}

	protected virtual bool IsNoPool()
	{
		return false;
	}

	public override async Task<DataPipeline> CreatePipelineAsync()
	{
		DataSourceBuilder builder = new DataSourceBuilder(Factory, Parent);
		DataProcessingUnitBuilder dataProcessingUnitBuilder = await ConfigPipelineAsync(builder);
		if (IsNoPool())
		{
			return Local.BuildDataPipeline(dataProcessingUnitBuilder);
		}
		DataPoolBuilder builder2 = dataProcessingUnitBuilder.ToPool();
		builder2 = await ConfigPoolAsync(builder2);
		return Local.BuildDataPipeline(builder2);
	}

	protected abstract Task<DataProcessingUnitBuilder> ConfigPipelineAsync(DataSourceBuilder builder);

	protected abstract Task<DataPoolBuilder> ConfigPoolAsync(DataPoolBuilder builder);
}
