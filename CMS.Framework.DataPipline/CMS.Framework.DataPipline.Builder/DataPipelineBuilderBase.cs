using System.Collections.Generic;
using Autofac;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.Builder;

public abstract class DataPipelineBuilderBase
{
	public DataPipelineBuilderBase Parent { get; private set; }

	public DataPipelineBuilderBase(DataPipelineBuilderBase parent)
	{
		Parent = parent;
	}

	public abstract List<IDataPipelineParts> Build(ILifetimeScope scope);
}
