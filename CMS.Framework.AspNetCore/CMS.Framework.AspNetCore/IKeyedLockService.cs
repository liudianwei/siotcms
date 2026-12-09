using System;
using System.Threading;
using System.Threading.Tasks;

namespace CMS.Framework.AspNetCore;

public interface IKeyedLockService
{
	Task<IDisposable> AcquireLockAsync(string key, CancellationToken cancellationToken = default(CancellationToken));

	Task<IDisposable> AcquireLockAsync(string key, TimeSpan timeout, CancellationToken cancellationToken = default(CancellationToken));
}
