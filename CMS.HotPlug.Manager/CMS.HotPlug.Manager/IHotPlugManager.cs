using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Manager.Models;

namespace CMS.HotPlug.Manager;

public interface IHotPlugManager
{
	HotPlugManager? ZipManager { get; set; }

	void AppointZipManager(string packagePath);

	IEnumerable<RegistryHotPlugInfo> GetHotPlugInfos();

	Task<InstallResult> InstallHotPlugs(IEnumerable<string> hotPlugIds, Action<Progress>? progressChanged, CancellationToken cancellationToken = default(CancellationToken));

	UninstallResult UninstallHotPlugs(IEnumerable<string> hotPlugIds);

	ExportResult Export(IEnumerable<string> hotPlugIds, string path);

	BlockResult Switch(IEnumerable<string> hotPlugIds, bool enable);

	void AppointZipPatchManager(string localFile);
}
