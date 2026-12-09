using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace CMS.Unit.Connection.Models.Utils;

public class AesHelper
{
	private static byte[] _KEY = Encoding.UTF8.GetBytes("TbYYPFKe3C26uARYM0Wp/Fc8kzWFeMq0");

	private static byte[] _IV = Encoding.UTF8.GetBytes("MLlkjgO7Xar6xniK");

	public static byte[] AESEncrypt(string plainText)
	{
		using Aes aes = Aes.Create();
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream stream = new CryptoStream(memoryStream, aes.CreateEncryptor(_KEY, _IV), CryptoStreamMode.Write);
		using (StreamWriter streamWriter = new StreamWriter(stream))
		{
			streamWriter.Write(plainText);
		}
		return memoryStream.ToArray();
	}

	public static string AESDecrypt(byte[] cipherText)
	{
		using Aes aes = Aes.Create();
		using MemoryStream stream = new MemoryStream(cipherText);
		using CryptoStream stream2 = new CryptoStream(stream, aes.CreateDecryptor(_KEY, _IV), CryptoStreamMode.Read);
		using StreamReader streamReader = new StreamReader(stream2);
		return streamReader.ReadToEnd();
	}
}
