using System;
using System.Collections.Generic;
using System.IO;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;

namespace CMS.Unit.Data.Abstractions.DataSetProviders.Models;

public abstract class QueryExcelResultBase : IDisposable
{
	public IList<GetDataResultBack?> Backs { get; }

	protected QueryExcelResultBase(IList<GetDataResultBack?> backs)
	{
		Backs = backs;
	}

	protected virtual void OnToExceling()
	{
	}

	public Stream? ToExcel()
	{
		OnToExceling();
		MemoryStream stream = SharedMemoryStream.StreamManager.GetStream();
		ToExcel(stream);
		stream.Position = 0L;
		return stream;
	}

	public abstract bool ToExcel(Stream stream);

	public void Dispose()
	{
		if (Backs != null)
		{
			for (int i = 0; i < Backs.Count; i++)
			{
				Backs[i]?.Dispose();
			}
		}
		GC.SuppressFinalize(this);
		OnDisposed();
	}

	protected virtual void OnDisposed()
	{
	}
}
