using System.Collections.Generic;

namespace CMS.Data.Stressing;

public class DataStore
{
	private IList<DataStore> dataStores;

	public string Id { get; }

	public string Name { get; }

	public IList<DataStore> Children => dataStores;

	public DataStore(string id, string name)
	{
		Id = id;
		Name = name;
	}

	public DataStore Trim()
	{
		DataStore dataStore = new DataStore(Id, Name);
		if (dataStores != null)
		{
			foreach (DataStore dataStore2 in dataStores)
			{
				dataStore.AddStore(dataStore2.Trim());
			}
		}
		return dataStore;
	}

	public void CleanNexts()
	{
		dataStores = null;
	}

	public DataStore AddStore(DataStore store)
	{
		if (dataStores == null)
		{
			dataStores = new List<DataStore>();
		}
		dataStores.Add(store);
		return this;
	}

	public IList<DataStore> FindStores(IReadOnlySet<string> ids)
	{
		List<DataStore> list = new List<DataStore>();
		if (ids.Contains(Id))
		{
			list.Add(this);
		}
		foreach (DataStore child in Children)
		{
			list.AddRange(child.FindStores(ids));
		}
		return list;
	}
}
