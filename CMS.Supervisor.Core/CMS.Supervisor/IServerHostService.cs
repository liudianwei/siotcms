using CMS.Supervisor.Models;

namespace CMS.Supervisor;

public interface IServerHostService
{
	void Start(ServerStartOptions options);

	void Stop();

	void GetProject();

	void GetPlugins();
}
