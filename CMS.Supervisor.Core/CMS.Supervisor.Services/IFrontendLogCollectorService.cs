using System;
using System.Threading;
using System.Threading.Tasks;

namespace CMS.Supervisor.Services;

public interface IFrontendLogCollectorService
{
	Task<(string FileName, byte[] Data)?> CollectAsync(DateTime startDate, DateTime endDate, CancellationToken ct);

	bool ReceiveUpload(string fileName, byte[] data);

	void OnClientConnected();

	void OnClientDisconnected();
}
