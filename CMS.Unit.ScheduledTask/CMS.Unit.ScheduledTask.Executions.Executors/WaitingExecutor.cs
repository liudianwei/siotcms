using System.Threading.Tasks;
using CMS.Framework.DataPipline;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class WaitingExecutor : ActionExecutorBase
{
	private readonly IExpressionExecutor _expressionExecutor;

	public WaitingExecutor(IExpressionExecutor expressionExecutor)
	{
		_expressionExecutor = expressionExecutor;
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		ActionExecutorTrack track = AppendNewTrack("[调用]系统.等待");
		string expression = ExecutorHelper.ValidateExpression(ExecutorHelper.ValidateArguments(node)[0]);
		int? num = ObjectConverter.ToInt(await _expressionExecutor.ExecuteAsync(expression), 0);
		if (num < 0)
		{
			num = 0;
		}
		track.SetTitle($"[调用]系统.等待({num})").SetInput(null).SetOutput(new
		{
			执行结果 = true
		});
		await Task.Delay(num.Value);
	}
}
