using System;
using System.Collections.Generic;
using CMS.Framework.Diagnostics;

namespace Structing.Core;

public static class RegisteContextTraceExtensions
{
	public static void AddTraceAllSameName(this IRegisteContext context, string eventName)
	{
		string[] array = new string[1] { eventName };
		context.AddTrace(eventName, array, array, array);
	}

	public static void AddTrace(this IRegisteContext context, string eventName, IList<string>? eventSource = null, IList<string>? activitySource = null, IList<string>? meter = null)
	{
		context.AddTrace(new DiagnosticProvider(eventName, eventSource ?? Array.Empty<string>(), activitySource ?? Array.Empty<string>(), meter ?? Array.Empty<string>()));
	}

	public static void AddTrace(this IRegisteContext context, DiagnosticProvider provider)
	{
		(((DiagnosticProviderManager)context.Features["CMS.Diagnsotic.Manager"]) ?? throw new InvalidOperationException("The key CMS.Diagnsotic.Manager is not exist")).Add(provider);
	}
}
