using System;
using System.Collections.Generic;
using Autofac;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.Builder;

public class DataPoolBuilder : DataPipelineBuilderBase
{
	private readonly DataPipelineFactory _dataPipelineFactory;

	public IDataPoolConfig Config { get; private set; }

	public DataPoolBuilder(DataPipelineFactory dataPipelineFactory, DataPipelineBuilderBase? parent = null)
		: base(parent)
	{
		_dataPipelineFactory = dataPipelineFactory;
	}

	public override List<IDataPipelineParts> Build(ILifetimeScope scope)
	{
		Config.Check();
		List<IDataPipelineParts> list = Parent.Build(scope);
		IDataPipelineParts dataPipelineParts = _dataPipelineFactory.CreateDataPool(Config, scope);
		dataPipelineParts.Configure(list);
		list.Add(dataPipelineParts);
		return list;
	}

	public DataPoolBuilder WithConfig(IDataPoolConfig config)
	{
		Config = config ?? throw new ArgumentNullException("config");
		return this;
	}
}
