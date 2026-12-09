using System;
using System.Data;
using Ao.Stock.Mirror;

namespace CMS.DataPersistence;

public readonly struct ReaderWithTranslateResult(IDataReader dataReader, IQueryTranslateResult translateResult) : IDisposable
{
	public IDataReader DataReader { get; } = dataReader;

	public IQueryTranslateResult TranslateResult { get; } = translateResult;

	public void Dispose()
	{
		DataReader.Dispose();
	}
}
