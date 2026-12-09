using System;

namespace CMS.Unit.Authority.Services.Abstractions;

public interface ILoginFailCache
{
	int LoginFail(Guid userId);

	void Remove(Guid userId);

	int ClearTimeout();
}
