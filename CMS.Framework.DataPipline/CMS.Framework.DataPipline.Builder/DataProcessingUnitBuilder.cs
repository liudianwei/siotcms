using System;
using System.Collections.Generic;
using Autofac;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.Builder;

public class DataProcessingUnitBuilder : DataPipelineBuilderBase
{
	private readonly DataPipelineFactory _dataPipelineFactory;

	public IDataProcessingUnitConfig Config { get; private set; }

	public DataProcessingUnitBuilder(DataPipelineFactory dataPipelineFactory, DataPipelineBuilderBase? parent = null)
		: base(parent)
	{
		_dataPipelineFactory = dataPipelineFactory;
	}

	public override List<IDataPipelineParts> Build(ILifetimeScope scope)
	{
		Config.Check();
		List<IDataPipelineParts> list = Parent.Build(scope);
		IDataPipelineParts dataPipelineParts = _dataPipelineFactory.CreateDataProcessingUnit(Config, scope);
		dataPipelineParts.Configure(list);
		list.Add(dataPipelineParts);
		return list;
	}

	public DataProcessingUnitBuilder WithConfig(IDataProcessingUnitConfig config)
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
