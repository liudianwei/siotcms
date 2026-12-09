using System;
using Autofac;

namespace CMS.Framework.DataPipline.Builder;

public class DataPipelineBuilder
{
	private readonly ILifetimeScope _rootScope;

	public DataPipelineBuilder(ILifetimeScope rootScope)
	{
		_rootScope = rootScope ?? throw new ArgumentNullException("rootScope");
	}

	public DataPipeline BuildDataPipeline(DataPipelineBuilderBase builder)
	{
		ILifetimeScope lifetimeScope = _rootScope.BeginLifetimeScope();
		return new DataPipeline(builder.Build(lifetimeScope), lifetimeScope);
	}
}
