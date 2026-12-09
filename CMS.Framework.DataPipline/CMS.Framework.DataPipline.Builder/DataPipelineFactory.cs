using Autofac;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.DataPoolImpl;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.Builder;

public class DataPipelineFactory
{
	public IDataPipelineParts CreateDataSource(IDataSourceConfig config, ILifetimeScope scope)
	{
		NamedParameter namedParameter = new NamedParameter("config", config);
		return (IDataPipelineParts)scope.Resolve(config.HandlerType, namedParameter);
	}

	public IDataPipelineParts CreateDataProcessingUnit(IDataProcessingUnitConfig config, ILifetimeScope scope)
	{
		NamedParameter namedParameter = new NamedParameter("config", config);
		DataProcessingUnitBase inner = (DataProcessingUnitBase)scope.Resolve(config.HandlerType, namedParameter);
		PubSubClient pubSubClient = scope.Resolve<PubSubClient>();
		ILogger<DataProcessingUnitTransportDecorator> logger = scope.Resolve<ILogger<DataProcessingUnitTransportDecorator>>();
		return new DataProcessingUnitTransportDecorator(inner, pubSubClient, logger);
	}

	public IDataPipelineParts CreateDataPool(IDataPoolConfig config, ILifetimeScope scope)
	{
		NamedParameter namedParameter = new NamedParameter("config", config);
		DataPoolBase inner = (DataPoolBase)scope.Resolve(config.HandlerType, namedParameter);
		PubSubClient pubSubClient = scope.Resolve<PubSubClient>();
		ILogger<DataPoolTransportDecorator> logger = scope.Resolve<ILogger<DataPoolTransportDecorator>>();
		return new DataPoolTransportDecorator(inner, pubSubClient, logger);
	}
}
