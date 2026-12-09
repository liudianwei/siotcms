using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;

namespace CMS.Framework.Authorization.Utils;

public class SlmSignature
{
	private static byte[] appSecretKey = Encoding.UTF8.GetBytes("9c7e6db1-b76a-48a0-af77-1101ac93d225");

	public static string Sign(HttpMethod httpMethod, string? body, string uri)
	{
		string s = $"{httpMethod.ToString().ToUpper()}\n{((body == null) ? string.Empty : MD5Encrypt64(body))}\n{uri}";
		using HMACSHA256 hMACSHA = new HMACSHA256(appSecretKey);
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		return Convert.ToBase64String(hMACSHA.ComputeHash(bytes));
	}

	private static string MD5Encrypt64(string content)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(content);
		using MD5 mD = MD5.Create();
		return Convert.ToBase64String(mD.ComputeHash(bytes));
	}
}
