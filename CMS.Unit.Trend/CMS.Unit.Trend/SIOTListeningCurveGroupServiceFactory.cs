using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using CMS.Unit.Trend.Abstractions;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend;

public class SIOTListeningCurveGroupServiceFactory : ISIOTListeningCurveGroupServiceFactory
{
	private readonly ILifetimeScope _scope;

	private List<ISIOTListeningCurveGroupService> Workings = new List<ISIOTListeningCurveGroupService>();

	public SIOTListeningCurveGroupServiceFactory(ILifetimeScope scope)
	{
		_scope = scope ?? throw new ArgumentNullException("scope");
	}

	public async Task StartAsync(CurveGroup curveGroup)
	{
		await StopAsync(curveGroup.Id);
		ISIOTListeningCurveGroupService service = _scope.Resolve<ISIOTListeningCurveGroupService>();
		if (await service.AddListenAsync(curveGroup))
		{
			Workings.Add(service);
		}
	}

	public async Task StopAsync(int? curveGroupId)
	{
		ISIOTListeningCurveGroupService[] array = Workings.Where((ISIOTListeningCurveGroupService e) => !curveGroupId.HasValue || e.CurveGroupId == curveGroupId).ToArray();
		foreach (ISIOTListeningCurveGroupService item in array)
		{
			await item.CancelListenAsync();
			Workings.Remove(item);
		}
		await Task.CompletedTask;
	}
}
