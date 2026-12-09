using System.Collections.Concurrent;
using System.Threading;

namespace CMS.Unit.DataConfig.Jobs;

public class LockerManager
{
	public static readonly LockerManager Default = new LockerManager();

	private readonly ConcurrentDictionary<string, SemaphoreSlim> lockers = new ConcurrentDictionary<string, SemaphoreSlim>();

	public SemaphoreSlim Get(string key)
	{
		return lockers.AddOrUpdate(key, (string _) => new SemaphoreSlim(1, 1), (string _, SemaphoreSlim o) => o);
	}
}
