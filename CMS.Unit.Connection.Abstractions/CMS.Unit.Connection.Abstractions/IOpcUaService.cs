using System.Threading.Tasks;

namespace CMS.Unit.Connection.Abstractions;

public interface IOpcUaService
{
	Task StartServerAsync();

	void StopServer();
}
