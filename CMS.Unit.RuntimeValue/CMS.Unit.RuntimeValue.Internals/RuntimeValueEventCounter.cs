using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Diagnostics.Generator.Core.Annotations;
using Diagnostics.Helpers;
using Diagnostics.Helpers.Annotations;

namespace CMS.Unit.RuntimeValue.Internals;

[EventPipeProvider("CMS.RuntimeValue", EventLevel.Informational)]
[CounterMapping(ForAnysProviders = true, ForProviders = new string[] { "CMS.RuntimeValue" }, WithInterval = true, WithCreator = true, CreatorHasInstance = true)]
internal class RuntimeValueEventCounter : IEventCounter<RuntimeValueEventCounter>, IEventCounterProvider
{
	[CounterItem("runtime-value-changed-total")]
	private ICounterPayload? runtimeValueChangedTotal;

	[CounterItem("runtime-value-changed-pre")]
	private ICounterPayload? runtimeValueChangedPre;

	[CounterItem("runtime-value-write-total")]
	private ICounterPayload? runtimeValueWriteTotal;

	[CounterItem("runtime-value-write-pre")]
	private ICounterPayload? runtimeValueWritePre;

	[CounterItem("runtime-value-read-total")]
	private ICounterPayload? runtimeValueReadTotal;

	[CounterItem("runtime-value-read-pre")]
	private ICounterPayload? runtimeValueReadPre;

	[CounterItem("runtime-value-read-fail")]
	private ICounterPayload? runtimeValueReadFail;

	[CounterItem("runtime-value-write-fail")]
	private ICounterPayload? runtimeValueWriteFail;

	[CounterItem("runtime-value-read-ex-fail")]
	private ICounterPayload? runtimeValueReadExFail;

	private static readonly IReadOnlyDictionary<string, Action<RuntimeValueEventCounter, ICounterPayload>> valueSetter = new Dictionary<string, Action<RuntimeValueEventCounter, ICounterPayload>>
	{
		["runtime-value-changed-total"] = (RuntimeValueEventCounter t, ICounterPayload p) =>
		{
			Volatile.Write(ref t.runtimeValueChangedTotal, p);
		},
		["runtime-value-changed-pre"] = (RuntimeValueEventCounter t, ICounterPayload p) =>
		{
			Volatile.Write(ref t.runtimeValueChangedPre, p);
		},
		["runtime-value-write-total"] = (RuntimeValueEventCounter t, ICounterPayload p) =>
		{
			Volatile.Write(ref t.runtimeValueWriteTotal, p);
		},
		["runtime-value-write-pre"] = (RuntimeValueEventCounter t, ICounterPayload p) =>
		{
			Volatile.Write(ref t.runtimeValueWritePre, p);
		},
		["runtime-value-read-total"] = (RuntimeValueEventCounter t, ICounterPayload p) =>
		{
			Volatile.Write(ref t.runtimeValueReadTotal, p);
		},
		["runtime-value-read-pre"] = (RuntimeValueEventCounter t, ICounterPayload p) =>
		{
			Volatile.Write(ref t.runtimeValueReadPre, p);
		},
		["runtime-value-read-fail"] = (RuntimeValueEventCounter t, ICounterPayload p) =>
		{
			Volatile.Write(ref t.runtimeValueReadFail, p);
		},
		["runtime-value-write-fail"] = (RuntimeValueEventCounter t, ICounterPayload p) =>
		{
			Volatile.Write(ref t.runtimeValueWriteFail, p);
		},
		["runtime-value-read-ex-fail"] = (RuntimeValueEventCounter t, ICounterPayload p) =>
		{
			Volatile.Write(ref t.runtimeValueReadExFail, p);
		}
	};

	private static readonly HashSet<string> forProviderNames = new HashSet<string> { "CMS.RuntimeValue" };

	public static IEnumerable<string> SupportEventNames => valueSetter.Keys;

	public static int SupportEventNameCount => valueSetter.Count;

	public ICounterPayload? RuntimeValueChangedTotal => Volatile.Read(ref runtimeValueChangedTotal);

	public ICounterPayload? RuntimeValueChangedPre => Volatile.Read(ref runtimeValueChangedPre);

	public ICounterPayload? RuntimeValueWriteTotal => Volatile.Read(ref runtimeValueWriteTotal);

	public ICounterPayload? RuntimeValueWritePre => Volatile.Read(ref runtimeValueWritePre);

	public ICounterPayload? RuntimeValueReadTotal => Volatile.Read(ref runtimeValueReadTotal);

	public ICounterPayload? RuntimeValueReadPre => Volatile.Read(ref runtimeValueReadPre);

	public ICounterPayload? RuntimeValueReadFail => Volatile.Read(ref runtimeValueReadFail);

	public ICounterPayload? RuntimeValueWriteFail => Volatile.Read(ref runtimeValueWriteFail);

	public ICounterPayload? RuntimeValueReadExFail => Volatile.Read(ref runtimeValueReadExFail);

	public static int? SupportProviderCount => null;

	public static bool ForAnysProviders => true;

	public static IEnumerable<string> ForProviderNames => forProviderNames;

	public bool AllNotNull
	{
		get
		{
			if (RuntimeValueChangedTotal != null && RuntimeValueChangedPre != null && RuntimeValueWriteTotal != null && RuntimeValueWritePre != null && RuntimeValueReadTotal != null && RuntimeValueReadPre != null && RuntimeValueReadFail != null && RuntimeValueWriteFail != null)
			{
				return RuntimeValueReadExFail != null;
			}
			return false;
		}
	}

	public IEnumerable<string> EventNames => valueSetter.Keys;

	public int EventNameCount => valueSetter.Count;

	public event EventHandler? Changed;

	public static bool IsSupportEventName(string name)
	{
		return valueSetter.ContainsKey(name);
	}

	public static bool IsSupportProviderNames(string name)
	{
		return forProviderNames.Contains(name);
	}

	public void Reset()
	{
		Volatile.Write(ref runtimeValueChangedTotal, null);
		Volatile.Write(ref runtimeValueChangedPre, null);
		Volatile.Write(ref runtimeValueWriteTotal, null);
		Volatile.Write(ref runtimeValueWritePre, null);
		Volatile.Write(ref runtimeValueReadTotal, null);
		Volatile.Write(ref runtimeValueReadPre, null);
		Volatile.Write(ref runtimeValueReadFail, null);
		Volatile.Write(ref runtimeValueWriteFail, null);
		Volatile.Write(ref runtimeValueReadExFail, null);
	}

	public bool TryGetCounterPayload(string name, out ICounterPayload? payload)
	{
		switch (name)
		{
		case "runtime-value-changed-total":
			payload = RuntimeValueChangedTotal;
			return true;
		case "runtime-value-changed-pre":
			payload = RuntimeValueChangedPre;
			return true;
		case "runtime-value-write-total":
			payload = RuntimeValueWriteTotal;
			return true;
		case "runtime-value-write-pre":
			payload = RuntimeValueWritePre;
			return true;
		case "runtime-value-read-total":
			payload = RuntimeValueReadTotal;
			return true;
		case "runtime-value-read-pre":
			payload = RuntimeValueReadPre;
			return true;
		case "runtime-value-read-fail":
			payload = RuntimeValueReadFail;
			return true;
		case "runtime-value-write-fail":
			payload = RuntimeValueWriteFail;
			return true;
		case "runtime-value-read-ex-fail":
			payload = RuntimeValueReadExFail;
			return true;
		default:
			payload = null;
			return false;
		}
	}

	public async Task OnceAsync(CancellationToken token = default(CancellationToken))
	{
		TaskCompletionSource taskSource = new TaskCompletionSource();
		if (token.CanBeCanceled)
		{
			token.Register(() =>
			{
				taskSource.TrySetCanceled();
			});
		}
		EventHandler handler = (object? _, EventArgs __) =>
		{
			if (AllNotNull)
			{
				taskSource.TrySetResult();
			}
		};
		Changed += handler;
		try
		{
			await taskSource.Task;
		}
		finally
		{
			Changed -= handler;
		}
	}

	protected void RaiseChanged()
	{
		Changed?.Invoke(this, EventArgs.Empty);
	}

	public RuntimeValueEventCounter Copy()
	{
		return (RuntimeValueEventCounter)MemberwiseClone();
	}

	public void Update(ICounterPayload payload)
	{
		if ((payload.TraceEvent != null || payload.WrittenEventArgs != null) && forProviderNames.Contains(payload.TraceEvent?.ProviderName ?? payload.EventSource.Name) && payload.Name != null && valueSetter.TryGetValue(payload.Name, out Action<RuntimeValueEventCounter, ICounterPayload> value))
		{
			value(this, payload);
			OnUpdated(payload);
		}
	}

	protected virtual void OnUpdated(ICounterPayload payload)
	{
		RaiseChanged();
	}

	public virtual void WriteTo(TextWriter tw)
	{
		int val = 0;
		ICounterPayload counterPayload = RuntimeValueChangedTotal;
		ICounterPayload counterPayload2 = RuntimeValueChangedPre;
		ICounterPayload counterPayload3 = RuntimeValueWriteTotal;
		ICounterPayload counterPayload4 = RuntimeValueWritePre;
		ICounterPayload counterPayload5 = RuntimeValueReadTotal;
		ICounterPayload counterPayload6 = RuntimeValueReadPre;
		ICounterPayload counterPayload7 = RuntimeValueReadFail;
		ICounterPayload counterPayload8 = RuntimeValueWriteFail;
		ICounterPayload counterPayload9 = RuntimeValueReadExFail;
		val = Math.Max(val, (counterPayload?.DisplayName?.Length).GetValueOrDefault());
		val = Math.Max(val, (counterPayload2?.DisplayName?.Length).GetValueOrDefault());
		val = Math.Max(val, (counterPayload3?.DisplayName?.Length).GetValueOrDefault());
		val = Math.Max(val, (counterPayload4?.DisplayName?.Length).GetValueOrDefault());
		val = Math.Max(val, (counterPayload5?.DisplayName?.Length).GetValueOrDefault());
		val = Math.Max(val, (counterPayload6?.DisplayName?.Length).GetValueOrDefault());
		val = Math.Max(val, (counterPayload7?.DisplayName?.Length).GetValueOrDefault());
		val = Math.Max(val, (counterPayload8?.DisplayName?.Length).GetValueOrDefault());
		val = Math.Max(val, (counterPayload9?.DisplayName?.Length).GetValueOrDefault());
		if (counterPayload != null)
		{
			tw.WriteLine($"{{0,-{val}}} {{1}} {{2}}", counterPayload.DisplayName, counterPayload.Value, counterPayload.Unit);
		}
		if (counterPayload2 != null)
		{
			tw.WriteLine($"{{0,-{val}}} {{1}} {{2}}", counterPayload2.DisplayName, counterPayload2.Value, counterPayload2.Unit);
		}
		if (counterPayload3 != null)
		{
			tw.WriteLine($"{{0,-{val}}} {{1}} {{2}}", counterPayload3.DisplayName, counterPayload3.Value, counterPayload3.Unit);
		}
		if (counterPayload4 != null)
		{
			tw.WriteLine($"{{0,-{val}}} {{1}} {{2}}", counterPayload4.DisplayName, counterPayload4.Value, counterPayload4.Unit);
		}
		if (counterPayload5 != null)
		{
			tw.WriteLine($"{{0,-{val}}} {{1}} {{2}}", counterPayload5.DisplayName, counterPayload5.Value, counterPayload5.Unit);
		}
		if (counterPayload6 != null)
		{
			tw.WriteLine($"{{0,-{val}}} {{1}} {{2}}", counterPayload6.DisplayName, counterPayload6.Value, counterPayload6.Unit);
		}
		if (counterPayload7 != null)
		{
			tw.WriteLine($"{{0,-{val}}} {{1}} {{2}}", counterPayload7.DisplayName, counterPayload7.Value, counterPayload7.Unit);
		}
		if (counterPayload8 != null)
		{
			tw.WriteLine($"{{0,-{val}}} {{1}} {{2}}", counterPayload8.DisplayName, counterPayload8.Value, counterPayload8.Unit);
		}
		if (counterPayload9 != null)
		{
			tw.WriteLine($"{{0,-{val}}} {{1}} {{2}}", counterPayload9.DisplayName, counterPayload9.Value, counterPayload9.Unit);
		}
	}

	public override string ToString()
	{
		StringWriter stringWriter = new StringWriter();
		WriteTo(stringWriter);
		return stringWriter.ToString();
	}
}
