using Autofac;
using Autofac.Extras.DynamicProxy;
using CMS.Framework.AOP.Interceptors;
using CMS.Unit.Trend.Abstractions;
using CMS.Unit.Trend.Abstractions.Abstractions;
using CMS.Unit.Trend.Repository;
using CMS.Unit.Trend.Services;

namespace CMS.Unit.Trend;

public static class ContainerBuilderExtensions
{
	public static ContainerBuilder AddCore(this ContainerBuilder builder)
	{
		builder.RegisterType<MyUnitOfWork>().InstancePerLifetimeScope();
		builder.RegisterType<TransactionInterceptor<MyUnitOfWork>>().InstancePerLifetimeScope();
		builder.RegisterType<CurveService>().As<ICurveService>().InstancePerLifetimeScope()
			.EnableInterfaceInterceptors()
			.InterceptedBy(typeof(TransactionInterceptor<MyUnitOfWork>));
		builder.RegisterType<CurveBusinessLabelService>().As<ICurveBusinessLabelService>().InstancePerLifetimeScope()
			.EnableInterfaceInterceptors()
			.InterceptedBy(typeof(TransactionInterceptor<MyUnitOfWork>));
		builder.RegisterType<CurveBusinessLabelTableService>().As<ICurveBusinessLabelTableService>().InstancePerLifetimeScope()
			.EnableInterfaceInterceptors()
			.InterceptedBy(typeof(TransactionInterceptor<MyUnitOfWork>));
		builder.RegisterType<CurveGroupService>().As<ICurveGroupService>().InstancePerLifetimeScope()
			.EnableInterfaceInterceptors()
			.InterceptedBy(typeof(TransactionInterceptor<MyUnitOfWork>));
		builder.RegisterType<CurveBusinessLabelDataService>().As<ICurveBusinessLabelDataService>().InstancePerLifetimeScope()
			.EnableInterfaceInterceptors();
		builder.RegisterType<CurveAnalysisService>().As<ICurveAnalysisService>().InstancePerLifetimeScope()
			.EnableInterfaceInterceptors()
			.InterceptedBy(typeof(TransactionInterceptor<MyUnitOfWork>));
		return builder;
	}
}
