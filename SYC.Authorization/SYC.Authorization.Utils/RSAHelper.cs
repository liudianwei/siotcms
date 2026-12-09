using System;
using System.Security.Cryptography;

namespace SYC.Authorization.Utils;

internal class RSAHelper
{
	internal static byte[] SignRSA(byte[] data, string privateKey)
	{
		RSA rSA = RSA.Create();
		rSA.ImportRSAPrivateKey(Convert.FromBase64String(privateKey), out var _);
		return rSA.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
	}

	internal static bool VerifyRSA(byte[] data, byte[] sign, string publicKey)
	{
		RSA rSA = RSA.Create();
		rSA.ImportRSAPublicKey(Convert.FromBase64String(publicKey), out var _);
		return rSA.VerifyData(data, sign, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
	}
}
