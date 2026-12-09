using System;
using System.Collections;
using System.Collections.Generic;
using Ao.Stock.Mirror;
using CMS.DataPersistence;

namespace CMS.Unit.Spc.Services;

public class ListQueryResult : IQueryResult, IDisposable, IEnumerable, IQueryPathObtained
{
	private readonly List<object?> _list;

	public IQueryTranslateResult? TranslateResult { get; set; }

	public bool SupportCount => true;

	public int Count => _list.Count;

	public ListQueryResult(List<object?> list)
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
