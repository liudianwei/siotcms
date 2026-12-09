using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.Formula.Abstractions.IServices;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Formula.Managers;

public class CurrentFormulaListener : IVariableChannelListener
{
	private readonly IServiceProvider _serviceProvider;

	private readonly ILogger<CurrentFormulaListener> _logger;

	public CurrentFormulaListener(ILogger<CurrentFormulaListener> logger, IServiceProvider serviceProvider)
	{
		_logger = logger;
		_serviceProvider = serviceProvider;
	}

	public async Task RunAsync(TagChangedEventArgs args, CancellationToken token)
	{
		TagValueChanged tagValueChanged = args.Changeds.FirstOrDefault((TagValueChanged a) => a.Name == "Formula_CurrentPosition");
		if (tagValueChanged == null)
		{
			return;
		}
		_logger.LogInformation("已监听到当前应用配方变量的变化，新值为：{Value}", tagValueChanged.New?.Value);
		using IServiceScope scope = _serviceProvider.CreateScope();
		await scope.ServiceProvider.GetRequiredService<IDataFormulaService>().UpdateUseStatusAsync(tagValueChanged).ConfigureAwait(continueOnCapturedContext: false);
	}
}
