using System;
using System.Threading.Tasks;

namespace CMS.Plugin.RuntimeVariable;

public static class SiotCollectState
{
	private static bool _state;

	public static bool State => _state;

	public static event Action? OnCollectStarted;

	public static event Action? OnCollectStopped;

	public static void Reset()
	{
		if (_state)
		{
			_state = false;
			Task.Run(() =>
			{
				OnCollectStopped?.Invoke();
			});
		}
	}

	public static void Set()
	{
		if (!_state)
		{
			_state = true;
			Task.Run(async () =>
			{
				await Task.Delay(TimeSpan.FromSeconds(1.0));
				OnCollectStarted?.Invoke();
			});
		}
	}
}
