using System.Text.Json;

namespace CMS.Plugin.View.Models;

internal class ThermalImagingPeripheralParamters
{
	public static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	public ThermalImagingTypes Type { get; set; }

	public string Name { get; set; }

	public ThermalImagingFactorys Factory { get; set; }

	public string Ip { get; set; }

	public int HttpPort { get; set; }

	public int ServicePort { get; set; }

	public string UserName { get; set; }

	public string Password { get; set; }

	public uint DChanTotalNum { get; set; }

	public int StartDChan { get; set; }
}
