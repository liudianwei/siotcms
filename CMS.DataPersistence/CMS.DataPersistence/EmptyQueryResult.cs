using System;
using System.Collections;
using Ao.Stock.Mirror;

namespace CMS.DataPersistence;

public class EmptyQueryResult : IQueryResult, IDisposable, IEnumerable, IQueryPathObtained
{
	private class EmptyEnumerator : IEnumerator
	{
		public static readonly EmptyEnumerator Instance = new EmptyEnumerator();

		public object? Current { get; set; }

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	public bool SupportCount { get; set; }

	public int Count { get; set; }

	public IQueryTranslateResult? TranslateResult { get; }

	public EmptyQueryResult(IQueryTranslateResult? translateResult)
	{
		TranslateResult = translateResult;
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
		OnDisposed();
	}

	protected virtual void OnDisposed()
	{
	}

	public IEnumerator GetEnumerator()
	{
		return EmptyEnumerator.Instance;
	}
}
