using System.Collections.Generic;

namespace CMS.Plugin.Data.Hubs;

public class DataCahceDispatcher : List<DataRoot>
{
	public static DataCahceDispatcher Instance { get; } = new DataCahceDispatcher();

	public object SyncRoot { get; } = new object();
}
