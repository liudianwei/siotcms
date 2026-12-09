using CMS.Supervisor.ProcessRunners;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CMS.Supervisor.Models;

public class ProcessStatus : ObservableObject
{
	private string name;

	private ProcessRunnerState state;

	private string? message;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (name != value)
			{
				name = value;
				this.OnPropertyChanged("Name");
			}
		}
	}

	public ProcessRunnerState State
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return state;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if (state != value)
			{
				state = value;
				this.OnPropertyChanged("State");
			}
		}
	}

	public string? Message
	{
		get
		{
			return message;
		}
		set
		{
			if (message != value)
			{
				message = value;
				this.OnPropertyChanged("Message");
			}
		}
	}

	public ProcessRunner Runner { get; init; }

	public ProcessStatus(ProcessRunner runner)
	{
		Runner = runner;
		name = Runner.ProcessTitle;
	}

	public void Update()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		State = Runner.ProcessState;
	}
}
