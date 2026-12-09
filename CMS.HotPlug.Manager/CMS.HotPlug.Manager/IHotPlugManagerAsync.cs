using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Manager.Models;

namespace CMS.HotPlug.Manager;

public interface IHotPlugManagerAsync
{
	HotPlugManager? ZipManager { get; set; }

	Task AppointZipManagerAsync(string packagePath);

	IEnumerable<RegistryHotPlugInfo> GetHotPlugInfos();

	Task<InstallResult> InstallHotPlugs(IEnumerable<string> hotPlugIds, Action<Progress>? progressChanged, CancellationToken cancellationToken = default(CancellationToken));

	Task<UninstallResult> UninstallHotPlugsAsync(IEnumerable<string> hotPlugIds);

	Task<ExportResult> ExportAsync(IEnumerable<string> hotPlugIds, string path);

	Task<BlockResult> SwitchAsync(IEnumerable<string> hotPlugIds, bool enable);
}
