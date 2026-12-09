using System;
using System.Security.Cryptography;
using System.Text;

namespace CMS.Project;

public static class ProjectPasswordHelper
{
	private static string Rsa2048PublicKey;

	private static string Rsa2048PrivateKey;

	private static readonly RSACryptoServiceProvider rsa;

	static ProjectPasswordHelper()
	{
		Rsa2048PublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAjFHjDawuWHNlkFgsX6Cq\r\nqi1l7ZpSUtozsb7QdaW0VwknvAg/q+BFHRlryp9ifoeDwUkSOAniUjOoxYIBEFzf\r\n/x2H4xq1ZPEDL34ULxoSttVqEwOdYnnkhgTKzkqvuSawxIMxLuTBoG3BfB5kp9Ly\r\nf9ojluCNndEYJ1YO85vivcYCDkCsMph5JxibdxKMKcoIMDHWAi4cB7IVu2O4kmJC\r\nB86+ntrOlCxbuQ6dbARHhMXHSnW/lXi+wKmok15xyE4Zc8sulO0XDwY3Qpp5qyvG\r\npQsR2NaJ3e9Ars8wr6apcdEElG5AA1Ng+UM7ZAJl/GcgZ/Gx/dkRgO2wWX05hgX1\r\n6QIDAQAB";
		Rsa2048PrivateKey = "MIIEvQIBADANBgkqhkiG9w0BAQEFAASCBKcwggSjAgEAAoIBAQCMUeMNrC5Yc2WQ\r\nWCxfoKqqLWXtmlJS2jOxvtB1pbRXCSe8CD+r4EUdGWvKn2J+h4PBSRI4CeJSM6jF\r\nggEQXN//HYfjGrVk8QMvfhQvGhK21WoTA51ieeSGBMrOSq+5JrDEgzEu5MGgbcF8\r\nHmSn0vJ/2iOW4I2d0RgnVg7zm+K9xgIOQKwymHknGJt3EowpyggwMdYCLhwHshW7\r\nY7iSYkIHzr6e2s6ULFu5Dp1sBEeExcdKdb+VeL7AqaiTXnHIThlzyy6U7RcPBjdC\r\nmnmrK8alCxHY1ond70CuzzCvpqlx0QSUbkADU2D5QztkAmX8ZyBn8bH92RGA7bBZ\r\nfTmGBfXpAgMBAAECggEAM4Du/RrA3BhnJAcpKmR3oAUPz5mANAcBSHGIZFZRDk0+\r\n92ZzsGueEqM9DF9aMKUe+DgQ5t7B4ngxr2UbbN0aHrLBKNupzwYjrC/zyqIgUlmd\r\nGKOQBhBFj+d8ZSHGxAfuhAK/b73pUDBY/2zMd0kXV1RDEeMUN+QCoJWW4VXLcOoK\r\nmEuqgjxWBOO07xg5iYEXumwUMNVHC2/BFllXTqYz+AgWcjoBl1lf9GGwfxssLlC2\r\n4y68FpBga2W6qNeQqa8/vbKvJgeq18YoZELD8Xejnd+aqCZvQYuertX4R6TWp6tf\r\nPnRGJBtHnqZwLmJVDbveKrggncWcrSdInJ7hPMAZgQKBgQDh6A/NQDx8lLhNh+k7\r\n6qWtG/b2Kl25LSC407NwiLWa6IWGJg1w9VXmjezj2V+F6F/Z+OMpofAtERCJ2hS+\r\nJ1ueduWFhziWAaRcX6YfVjdE1kmNXgEWivk96er0AZUujuc+8TA1JT+N/zCuBt8i\r\ncLo2p3FgufJ1Kzh6iAeAZg8MOQKBgQCfAx8vfQ/RLknZ4d4Tk/GRf4cI3rSJXwjO\r\nZ2F35W6aDQ4hLC8Csx9NBIvvpf6owYpy/JvSA10+mqRTYubyVJGJDrqioO6tGJE4\r\n178bfJofDW/EvZIPK3gDs2Y7MbOMUCJ0Js6s4ajO7EIX0l4cacqQQ/OXTZqpoSbB\r\nVC8ywmeXMQKBgF17mo5lNqKXKG1tAKc6wrSQDfJwNbibZB8X+/llmUExV4/bz1Qf\r\nMhzmPlFLcqwHLSMWS2q/CJSdqypghJTr1I4OxYwsGM56f3l6W1Q8aUKjKmzFqc2a\r\nVOm6EvBGd2V83VS+miRj9ZjdMVfSoCOwYl6bi99rE1pJOGX8RJ5tnWyBAoGAWelI\r\n+/AqPmx/A71MdiOER3Ilp6VNzhM3hoY8PbA0ftT89VLnbg5cl48HlUV2HnP5VhVy\r\nAik200xbuG7HCaU5+Zajf4uiCaxHiS2s+NzWxNIzLbrHWN6KaQVKvBPZY3B4WtcK\r\nrASZEA/VO2UPI9/J0xMpLJeL6Xie0lhIq9ny+zECgYEAksZgg7eKr0AsUzktTJoq\r\n3OCEc5m74WigRzwsgjiDeaVX5RVk4O7WLE2TAmVxT5QQfa399Oz95P1S7JfR9FoL\r\nKBDnG5krWDbmOpE3XjJ6XS+R5yW0pWHViocPmi5ZX8cN+qOzruhEMHKyQ3R3V+w5\r\nnibc1ceZradcT5AtvDmTo3Q=";
		rsa = new RSACryptoServiceProvider(2048);
		rsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(Rsa2048PublicKey), out var bytesRead);
		rsa.ImportPkcs8PrivateKey(Convert.FromBase64String(Rsa2048PrivateKey), out bytesRead);
	}

	public static string Encrypt(string value)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		return Convert.ToBase64String(rsa.Encrypt(bytes, RSAEncryptionPadding.Pkcs1));
	}

	public static string Decrypt(string value)
	{
		byte[] data = Convert.FromBase64String(value);
		byte[] bytes = rsa.Decrypt(data, RSAEncryptionPadding.Pkcs1);
		return Encoding.UTF8.GetString(bytes);
	}
}
