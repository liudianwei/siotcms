namespace CMS.Data.Stressing;

public class DataStoreGroup : DataStore
{
	public DataTypes Types { get; }

	public DataStoreGroup(string id, string name, DataTypes types)
		: base(id, name)
	{
		Types = types;
	}

	public new DataStoreGroup AddStore(DataStore store)
	{
		base.AddStore(store);
		return this;
	}
}
