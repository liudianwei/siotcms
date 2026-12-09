using System.Security.Cryptography;
using System.Text;

namespace SYC.Authorization.Utils;

internal class AESHelper
{
	internal static AESKey GetAESKey()
	{
		Aes aes = Aes.Create();
		aes.KeySize = 256;
		aes.GenerateKey();
		aes.GenerateIV();
		return new AESKey
		{
			Key = aes.Key,
			IV = aes.IV
		};
	}

	internal static byte[] EncryptAES(string content, byte[] key, byte[] iv)
	{
		Aes aes = Aes.Create();
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		aes.Key = key;
		aes.IV = iv;
		ICryptoTransform cryptoTransform = aes.CreateEncryptor();
		byte[] bytes = Encoding.UTF8.GetBytes(content);
		return cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
	}

	internal static string DecryptAES(byte[] content, byte[] key, byte[] iv)
	{
		Aes aes = Aes.Create();
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		aes.Key = key;
		aes.IV = iv;
		ICryptoTransform cryptoTransform = aes.CreateDecryptor();
		return Encoding.UTF8.GetString(cryptoTransform.TransformFinalBlock(content, 0, content.Length));
	}
}
