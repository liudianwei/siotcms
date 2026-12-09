using System;
using System.Collections.Generic;
using Ao.Stock.Mirror;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class GetDataBack : IDisposable
{
	public Dictionary<string, string> KeyNameMap { get; set; }

	public IReadOnlyList<IQueryTranslateResult> QueryTranslateResults { get; set; }

	public virtual void Dispose()
	{
		GC.SuppressFinalize(this);
	}
}
