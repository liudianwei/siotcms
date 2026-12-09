using System;
using System.Collections.Generic;

namespace CMS.Data.Stressing;

public class DataEntityCollection : List<DataEntity>, IDisposable
{
	public bool AlreadyWritten { get; }

	public DataEntityCollection(bool alreadyWritten = false)
	{
	}

	public void Dispose()
	{
		using List<DataEntity>.Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Dispose();
		}
	}
}
