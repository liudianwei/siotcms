namespace CMS.Plugin.Data.Hubs;

public class DataRoot
{
	public string ConnectionId { get; }

	public string CallbackId { get; }

	public string TableId { get; }

	public string Id { get; }

	public DataFormatter[] Formatters { get; }

	public DataRoot(string connectionId, string callbackId, string tableId, string id, DataFormatter[] formatters)
	{
		ConnectionId = connectionId;
		CallbackId = callbackId;
		TableId = tableId;
		Formatters = formatters;
		Id = id;
	}
}
