using System;
using System.Collections;
using System.Collections.Generic;
using Ao.Stock.Mirror;
using CMS.DataPersistence;

namespace CMS.Unit.Spc.Services;

public class DictionaryListQueryResult : IQueryResult, IDisposable, IEnumerable, IQueryPathObtained
{
	private readonly List<IDictionary<string, object?>> _list;

	public IQueryTranslateResult? TranslateResult { get; }

	public bool SupportCount => true;

	public int Count => _list.Count;

	public DictionaryListQueryResult(List<IDictionary<string, object?>> list)
	{
		_list = list;
	}

	public IEnumerator GetEnumerator()
	{
		return _list.GetEnumerator();
	}

	public void Dispose()
	{
	}
}
