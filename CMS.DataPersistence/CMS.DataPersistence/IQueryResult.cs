using System;
using System.Collections;

namespace CMS.DataPersistence;

public interface IQueryResult : IDisposable, IEnumerable, IQueryPathObtained
{
	bool SupportCount { get; }

	int Count { get; }
}
