using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Structing.Web.Annotations;

namespace CMS.Plugin.RuntimeVariable;

[EnableHostedService]
public class SendVariableChangedHostedService : IHostedService
{
	private Task _task;

	private CancellationTokenSource _source;

	private TimeSpan _delay;

	private readonly IConfiguration _configuration;

	private readonly ILogger _logger;

	private readonly IVariableTypeDeterminer _typeDeterminer;

	private readonly VariableConfigEvents _variableConfigEvents;

	private readonly SendVariableChangedService _sendVariableChangedService;

	public SendVariableChangedHostedService(IConfiguration configuration, ILogger<SendVariableChangedHostedService> logger, SendVariableChangedService sendVariableChangedService, IVariableTypeDeterminer typeDeterminer, VariableConfigEvents variableConfigEvents)
	{
		_configuration = configuration;
		_logger = logger;
		_typeDeterminer = typeDeterminer;
		_variableConfigEvents = variableConfigEvents;
		_sendVariableChangedService = sendVariableChangedService;
	}

	public Task StartAsync(CancellationToken cancellationToken)
	{
		_source?.Dispose();
		_source = new CancellationTokenSource();
		_typeDeterminer.OnLoaded += OnVariablesLoaded;
		_variableConfigEvents.OnTagChanged += OnVariablesChanged;
		_task = Task.Factory.StartNew((Func<Task>)LoopSend, TaskCreationOptions.LongRunning);
		_delay = (int.TryParse(_configuration["VariablePushDelay"], out var result) ? TimeSpan.FromMilliseconds(result) : TimeSpan.FromMilliseconds(120.0));
		return Task.CompletedTask;
	}

	public Task StopAsync(CancellationToken cancellationToken)
	{
		_source?.Dispose();
		_typeDeterminer.OnLoaded -= OnVariablesLoaded;
		_variableConfigEvents.OnTagChanged -= OnVariablesChanged;
		return Task.CompletedTask;
	}

	private async void OnVariablesLoaded(object? sender, IVariableTypeDeterminer e)
	{
		if (_typeDeterminer.LoadParams != null)
		{
			await _sendVariableChangedService.SendInitValuesAsync(_typeDeterminer.LoadParams.Tags.Select((VarTag x) => x.ToInfo()));
		}
	}

	private async void OnVariablesChanged(VarTag[] tags)
	{
		if (tags.Length != 0)
		{
			await _sendVariableChangedService.SendInitValuesAsync(tags.Select((VarTag x) => x.ToInfo()));
		}
	}

	private async Task LoopSend()
	{
		_ = 1;
		try
		{
			CancellationToken token = _source.Token;
			while (!token.IsCancellationRequested)
			{
				await _sendVariableChangedService.SendChangedValuesAsync(token);
				await Task.Delay(_delay, token);
			}
		}
		finally
		{
			_logger.LogInformation("Exit the loop send");
		}
	}
}
