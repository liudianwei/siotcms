using System;
using System.Collections.Generic;
using System.Linq;
using SYC.Authorization.Utils;

namespace SYC.Authorization;

public static class License
{
	public static string Generate(string authContent, string privateKey)
	{
		AESKey aESKey = AESHelper.GetAESKey();
		byte[] array = AESHelper.EncryptAES(authContent, aESKey.Key, aESKey.IV);
		byte[] array2 = RSAHelper.SignRSA(array, privateKey);
		List<byte> list = new List<byte>();
		list.Add((byte)aESKey.Key.Length);
		list.AddRange(aESKey.Key);
		list.Add((byte)aESKey.IV.Length);
		list.AddRange(aESKey.IV);
		list.AddRange(BitConverter.GetBytes((ushort)array.Length));
		list.AddRange(array);
		list.AddRange(BitConverter.GetBytes((ushort)array2.Length));
		list.AddRange(array2);
		return Convert.ToBase64String(BitConverter.GetBytes((ushort)list.Count).Concat(list).ToArray());
	}

	public static string Verify(string licenseString, string publicKey)
	{
		byte[] array = Convert.FromBase64String(licenseString);
		if (array.Length <= 2)
		{
			return string.Empty;
		}
		byte[] array2 = array.Skip(2).ToArray();
		ushort num = BitConverter.ToUInt16(array, 0);
		if (array2.Length != num)
		{
			return string.Empty;
		}
		int num2 = 0;
		byte b = array2[num2];
		int num3 = num2 + 1;
		num2 = num3 + b;
		byte b2 = array2[num2];
		int num4 = num2 + 1;
		num2 = num4 + b2;
		ushort num5 = BitConverter.ToUInt16(array2, num2);
		int num6 = num2 + 2;
		num2 = num6 + num5;
		ushort num7 = BitConverter.ToUInt16(array2, num2);
		int num8 = num2 + 2;
		num2 = num8 + num7;
		if (num2 != array2.Length)
		{
			return string.Empty;
		}
		byte[] key = array2.Skip(num3).Take(b).ToArray();
		byte[] iv = array2.Skip(num4).Take(b2).ToArray();
		byte[] array3 = array2.Skip(num6).Take(num5).ToArray();
		byte[] sign = array2.Skip(num8).Take(num7).ToArray();
		if (!RSAHelper.VerifyRSA(array3, sign, publicKey))
		{
			return string.Empty;
		}
		return AESHelper.DecryptAES(array3, key, iv);
	}
}
