using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CMS.HotPlug.Core;
using CMS.HotPlug.Core.Enum;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Manager.Models;

namespace CMS.HotPlug.Manager.Utils;

internal class PackageBlocker
{
	private readonly Package _package;

	public PackageBlocker(Package package)
	{
		_package = package;
	}

	public BlockResult Switch(IEnumerable<string> hotPlugIds, bool enable)
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Invalid comparison between Unknown and I4
		if (!hotPlugIds.Any())
		{
			return new BlockResult();
		}
		Registry registry = _package.Registry;
		IEnumerable<RegistryHotPlugInfo> enumerable = ((registry == null) ? null : registry.RegistryInfos?.Where((RegistryHotPlugInfo o) => hotPlugIds.Contains(((HotPlugInfo)o).HotPlugId)));
		Dictionary<string, IEnumerable<string>> dictionary = _package.HotPlugFiles?.Where((KeyValuePair<string, IEnumerable<string>> o) => hotPlugIds.Contains(o.Key))?.ToDictionary((KeyValuePair<string, IEnumerable<string>> k) => k.Key, (KeyValuePair<string, IEnumerable<string>> v) => v.Value);
		if (enumerable == null || !enumerable.Any() || dictionary == null || !dictionary.Any())
		{
			return new BlockResult();
		}
		List<HotPlugBlockResult> list = new List<HotPlugBlockResult>();
		foreach (RegistryHotPlugInfo item in enumerable)
		{
			if (string.IsNullOrWhiteSpace(((HotPlugInfo)item).HotPlugId) || !dictionary.ContainsKey(((HotPlugInfo)item).HotPlugId) || !dictionary[((HotPlugInfo)item).HotPlugId].Any() || (enable && item.HotPlugStatus == (HotPlugStatus?)((HotPlugStatus)0)) || (!enable && (int)item.HotPlugStatus.GetValueOrDefault() == 1))
			{
				continue;
			}
			List<HotPlugDetailBlockResult> list2 = new List<HotPlugDetailBlockResult>();
			foreach (string item2 in dictionary[((HotPlugInfo)item).HotPlugId])
			{
				bool flag = false;
				string errorMsg = null;
				string text = null;
				if ((!enable && item2.EndsWith(".cmsblock")) || (enable && !item2.EndsWith(".cmsblock")))
				{
					flag = true;
					text = item2;
				}
				else
				{
					text = (enable ? item2.Remove(item2.Length - ".cmsblock".Length) : (item2 + ".cmsblock"));
					try
					{
						if (File.Exists(item2))
						{
							File.Move(item2, text);
						}
						flag = true;
					}
					catch (Exception ex)
					{
						flag = false;
						errorMsg = ex.Message;
					}
				}
				list2.Add(new HotPlugDetailBlockResult
				{
					SourceFileFullName = item2,
					DestFileFullName = text,
					ErrorMsg = errorMsg,
					IsSucceed = flag
				});
			}
			list.Add(new HotPlugBlockResult((HotPlugInfo)(object)item, list2));
		}
		return new BlockResult
		{
			Results = list
		};
	}
}
