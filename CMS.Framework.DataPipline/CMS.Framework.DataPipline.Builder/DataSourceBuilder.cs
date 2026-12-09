using System;
using System.Collections.Generic;
using Autofac;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.Builder;

public class DataSourceBuilder : DataPipelineBuilderBase
{
	private readonly DataPipelineFactory _dataPipelineFactory;

	public IDataSourceConfig Config { get; private set; }

	public DataSourceBuilder(DataPipelineFactory dataPipelineFactory, DataPipelineBuilderBase? parent = null)
		: base(parent)
	{
		_dataPipelineFactory = dataPipelineFactory;
	}

	public override List<IDataPipelineParts> Build(ILifetimeScope scope)
	{
		Config.Check();
		List<IDataPipelineParts> list = new List<IDataPipelineParts>();
		if (Parent != null)
		{
			list = Parent.Build(scope);
		}
		IDataPipelineParts dataPipelineParts = _dataPipelineFactory.CreateDataSource(Config, scope);
		dataPipelineParts.Configure(list);
		list.Add(dataPipelineParts);
		return list;
	}

	public DataSourceBuilder WithConfig(IDataSourceConfig config)
	{
		Config = config ?? throw new ArgumentNullException("config");
		return this;
	}

	public DataProcessingUnitBuilder AddProcessingUnit()
	{
		return new DataProcessingUnitBuilder(_dataPipelineFactory, this);
	}

	public DataPoolBuilder ToPool()
	{
		return new DataPoolBuilder(_dataPipelineFactory, this);
	}
}
