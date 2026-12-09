using System.Collections.Generic;
using Diagnostics.Helpers;

namespace CMS.Framework.Diagnostics;

public static class KnowsCounterProvider
{
	public const string Runtime = "runtime";

	public const string Kestrel = "kestrel";

	public const string AspNetCore = "aspnetcore";

	public const string AspNetCoreHttpConnection = "aspnetcore.httpconnection";

	public const string NetHttp = "net.http";

	public const string EFCoreSockets = "ef";

	public static IEnumerable<EventCounterCreaterIdentity> GetIdentities()
	{
		yield return new EventCounterCreaterIdentity("runtime", RuntimeEventSampleCreator.Instance);
		yield return new EventCounterCreaterIdentity("kestrel", KestrelEventSampleCreator.Instance);
		yield return new EventCounterCreaterIdentity("aspnetcore", AspNetCoreHostingEventSampleCreator.Instance);
		yield return new EventCounterCreaterIdentity("aspnetcore.httpconnection", AspNetCoreHttpConnectionEventSampleCreator.Instance);
		yield return new EventCounterCreaterIdentity("net.http", NetHttpEventSampleCreator.Instance);
		yield return new EventCounterCreaterIdentity("ef", EFCoreEventSampleCreator.Instance);
	}
}
