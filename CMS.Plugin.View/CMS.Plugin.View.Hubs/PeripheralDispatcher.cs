using CMS.Framework.Models.Hub;

namespace CMS.Plugin.View.Hubs;

internal class PeripheralDispatcher
{
	public static readonly DefaultConnectionDispatcher<PeripheralEventInfo> PeripheralDataDispatcher = new DefaultConnectionDispatcher<PeripheralEventInfo>();

	public static readonly DefaultConnectionDispatcher<PeripheralStatusInfo> PeripheralStatusDispatcher = new DefaultConnectionDispatcher<PeripheralStatusInfo>();
}
