using CMS.Unit.Alarm.Abstractions.Event;
using CMS.Unit.Alarm.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Adapters;
using CommandDotNet;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace CMS.Host;

[Command(Description = "Provide some CMS events listen")]
public class Events
{
	[Command(Description = "Provide listen variable change event")]
	public class Variable
	{
		public class VariableListenOptions : IArgumentModel
		{
			[Option("ignoreSystem", 155)]
			public bool IgnoreSystem { get; set; }
		}

		internal static VariableListenOptions Options;

		internal static bool IsListening;

		[Command("state")]
		public void State()
		{
			if (IsListening)
			{
				AnsiConsole.MarkupLine("[green]Is already listening![/]");
			}
			else
			{
				AnsiConsole.MarkupLine("[red]Is not listening![/]");
			}
		}

		[Command("start")]
		public void ListenVariableChanged(VariableListenOptions options)
		{
			if (IsListening)
			{
				AnsiConsole.MarkupLine("[red]Is already listening![/]");
			}
			else if (Program.CheckAndPrintIsRunning())
			{
				Options = options;
				IVariableDataCache requiredService = Program._host.Services.GetRequiredService<IVariableDataCache>();
				requiredService.TagChanged += OnTagChanged;
				AnsiConsole.MarkupLine("[green]Now listening variable changed[/]");
				IsListening = true;
			}
		}

		[Command("stop")]
		public void UnListenVariableChanged()
		{
			if (!IsListening)
			{
				AnsiConsole.MarkupLine("[red]Is not listening![/]");
			}
			else if (Program.CheckAndPrintIsRunning())
			{
				IVariableDataCache requiredService = Program._host.Services.GetRequiredService<IVariableDataCache>();
				requiredService.TagChanged -= OnTagChanged;
				AnsiConsole.MarkupLine("[green]Now stop listen variable changed[/]");
				IsListening = false;
			}
		}

		private static void OnTagChanged(object? sender, TagChangedEventArgs e)
		{
			if (e.Changeds.Count == 0 || (Options.IgnoreSystem && e.VariableAdapter is SystemVariableAdapter))
			{
				return;
			}
			Table table = new Table();
			table.AddColumns("Name", "old", "new");
			foreach (TagValueChanged changed in e.Changeds)
			{
				table.AddRow(new Markup(changed.Name), new Markup(changed.Old?.Value?.ToString() ?? string.Empty), new Markup(changed.New?.Value?.ToString() ?? string.Empty));
			}
			AnsiConsole.MarkupLine($"Adapter: [gray]{e.VariableAdapter}[/] Time: {e.Time:yyyy-MM-dd HH:mm:ss}");
			AnsiConsole.MarkupLine($"TraceId: [red]{e.TraceId}[/]");
			AnsiConsole.Write(table);
		}
	}

	[Command(Description = "Provide listen alarm event")]
	public class Alarm
	{
		private static bool IsListening;

		[Command("state")]
		public void State()
		{
			if (IsListening)
			{
				AnsiConsole.MarkupLine("[green]Is already listening![/]");
			}
			else
			{
				AnsiConsole.MarkupLine("[red]Is not listening![/]");
			}
		}

		[Command("start")]
		public void Start()
		{
			if (IsListening)
			{
				AnsiConsole.MarkupLine("[red]Is already listening![/]");
			}
			else if (Program.CheckAndPrintIsRunning())
			{
				VariableAlarmEventHandler requiredService = Program._host.Services.GetRequiredService<VariableAlarmEventHandler>();
				requiredService.OnVariableAlarmEvent += List_OnVariableAlarmEvent;
				AnsiConsole.MarkupLine("[green]Now listening alarm event[/]");
				IsListening = true;
			}
		}

		[Command("stop")]
		public void Stop()
		{
			if (!IsListening)
			{
				AnsiConsole.MarkupLine("[red]Is not listening![/]");
			}
			else if (Program.CheckAndPrintIsRunning())
			{
				VariableAlarmEventHandler requiredService = Program._host.Services.GetRequiredService<VariableAlarmEventHandler>();
				requiredService.OnVariableAlarmEvent += List_OnVariableAlarmEvent;
				AnsiConsole.MarkupLine("[green]Now stop listen alarm event[/]");
				IsListening = false;
			}
		}

		private static void List_OnVariableAlarmEvent(VariableAlarmEvent obj)
		{
			AnsiConsole.MarkupLine($"[{((obj.TriggerState == AlarmTriggerState.Active) ? "red" : "green")}]Alarm: {obj.Id} is {((obj.TriggerState == AlarmTriggerState.Active) ? string.Empty : "in")}active PointId: {obj.AlarmPointID}, Create at {obj.CreateTime:yyyy-MM-dd HH:mm:ss}[/]");
		}
	}

	[Subcommand(RenameAs = "variable")]
	public Variable Var { get; set; }

	[Subcommand(RenameAs = "alarm")]
	public Variable Alarms { get; set; }
}
