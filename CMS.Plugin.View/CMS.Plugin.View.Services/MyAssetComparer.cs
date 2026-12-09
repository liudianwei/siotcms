using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CMS.Plugin.View.Models;

namespace CMS.Plugin.View.Services;

/// <summary>
/// 我的资源排序器，先按资源类型（先图片再套件）排序，然后按文件名升序
/// </summary>
internal class MyAssetComparer : IComparer<ViewImage>
{
	public int Compare(ViewImage? x, ViewImage? y)
	{
		if (x == null || y == null)
		{
			return 0;
		}
		if (string.IsNullOrEmpty(x.Key) || string.IsNullOrEmpty(y.Key))
		{
			return 0;
		}
		string extension = Path.GetExtension(x.Key);
		string extension2 = Path.GetExtension(y.Key);
		AssetType? typeFromExt = GetTypeFromExt(extension);
		AssetType? typeFromExt2 = GetTypeFromExt(extension2);
		AssetType num = (typeFromExt.HasValue ? typeFromExt.Value : ((AssetType)0));
		int num2 = (int)(typeFromExt2.HasValue ? typeFromExt2.Value : ((AssetType)0));
		return (int)(num - num2) * 65535 + string.Compare(x.Key, y.Key, StringComparison.OrdinalIgnoreCase);
	}

	private AssetType? GetTypeFromExt(string ext)
	{
		if (Enumerable.Contains(AssetService.ImageExtensions, ext))
		{
			return AssetType.Image;
		}
		if (Enumerable.Contains(AssetService.KitExtensions, ext))
		{
			return AssetType.Kit;
		}
		return null;
	}
}
