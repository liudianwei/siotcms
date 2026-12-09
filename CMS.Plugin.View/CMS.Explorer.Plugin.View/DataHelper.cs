using System;
using System.Security.Cryptography;

namespace CMS.Explorer.Plugin.View;

internal static class DataHelper
{
	internal static string GetDataMD5(byte[] bytes)
	{
		using MD5 mD = MD5.Create();
		return BitConverter.ToString(mD.ComputeHash(bytes)).Replace("-", "").ToLower();
	}
}
