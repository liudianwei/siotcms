using System;
using System.Collections;
using System.Collections.Generic;

namespace CMS.Framework.Diagnostics;

public class DiagnosticProviderManager : IList<DiagnosticProvider>, ICollection<DiagnosticProvider>, IEnumerable<DiagnosticProvider>, IEnumerable
{
	private readonly List<DiagnosticProvider> providers = new List<DiagnosticProvider>();

	public DiagnosticProvider this[int index]
	{
		get
		{
			return providers[index];
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public int Count => providers.Count;

	public bool IsReadOnly => false;

	public bool HadName(string name)
	{
		for (int i = 0; i < Count; i++)
		{
			if (this[i].EventName == name)
			{
				return true;
			}
		}
		return false;
	}

	private void ThrowIfHadName(string name)
	{
		if (HadName(name))
		{
			throw new InvalidOperationException("The provider named " + name + " has existed");
		}
	}

	public void Add(DiagnosticProvider item)
	{
		ThrowIfHadName(item.EventName);
		providers.Add(item);
	}

	public void Clear()
	{
		providers.Clear();
	}

	public bool Contains(DiagnosticProvider item)
	{
		return providers.Contains(item);
	}

	public void CopyTo(DiagnosticProvider[] array, int arrayIndex)
	{
		providers.CopyTo(array, arrayIndex);
	}

	public IEnumerator<DiagnosticProvider> GetEnumerator()
	{
		return providers.GetEnumerator();
	}

	public int IndexOf(DiagnosticProvider item)
	{
		return providers.IndexOf(item);
	}

	public void Insert(int index, DiagnosticProvider item)
	{
		providers.Insert(index, item);
	}

	public bool Remove(DiagnosticProvider item)
	{
		return providers.Remove(item);
	}

	public void RemoveAt(int index)
	{
		providers.RemoveAt(index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
