using System;
using System.Threading;
using System.Threading.Tasks;
using AsyncKeyedLock;

namespace CMS.Framework.AspNetCore;

public class KeyedLockService : IKeyedLockService
{
	private readonly AsyncKeyedLocker<string> _keyedLocker;

	public KeyedLockService()
	{
		_keyedLocker = new AsyncKeyedLocker<string>((AsyncKeyedLockOptions o) =>
		{
			o.PoolSize = 20;
		});
	}

	public async Task<IDisposable> AcquireLockAsync(string key, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key", "Lock key cannot be null or empty.");
		}
		return await _keyedLocker.LockAsync(key, cancellationToken);
	}

	public async Task<IDisposable> AcquireLockAsync(string key, TimeSpan timeout, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key", "Lock key cannot be null or empty.");
		}
		return (await _keyedLocker.LockOrNullAsync(key, timeout, cancellationToken)) ?? throw new TimeoutException($"Timeout occurred (after {timeout.TotalMilliseconds}ms) while waiting for lock on key: '{key}'.");
	}
}
