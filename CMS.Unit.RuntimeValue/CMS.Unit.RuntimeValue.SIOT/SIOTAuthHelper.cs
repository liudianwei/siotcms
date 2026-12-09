using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using SYC.Authorization;
using SYC.Authorization.Models;

namespace CMS.Unit.RuntimeValue.SIOT;

internal class SIOTAuthHelper
{
	private const string CMS_PUBLIC_KEY = "<RSAKeyValue><Modulus>38APfvZbsegYoPS+zmNwNIUM5CbTOFk9Us8EMUE03CgKj6D+7JtLyahEUdGQJAtMYYERmo6QcwKkQo/EgZSwA3+vmisz9cAECEQjUOVCekNAqnikMc299A8TUolGZlpFEq/IjjpAyOzC7EfSGPSJdTGrfCm6i0xEjgWmtGi2zU6Bxi5bH8AGOF+OqK3FIyEYgMyW9NAh+UzIFSxA4gAb8LRNinYxCt7sETq/sG8+doZ8CGcaw4t8MsTjr4y3PUM1IuB3GpERfERd+h6tRhOTlAZ4pqzO9g/7XQlIKyXy0nfGQwxkWMTrKQbXVizZQxeQNOT7d6b/1J7M9sTTWIl/1Q==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

	private const string SIOT_PUBLIC_KEY = "<RSAKeyValue><Modulus>zSLGpqX49FiU8XEp8Bwyilgid0vVJFN/RNCUVb1//OxOl2TReK2+GpEAL9WX1pH9LP7ItF5O0clMuIQkroNOr+m6bsLWNEewVhanrX1ANZQq27CjUMVg4ttW/aTsNyFtKP5xxlx+ycFucZQmPWkxVw7UUHmnVXwMHlPJ2JFHjBX/ubjOr4wwMg0ndeqZxtKCM/ecTnCt/XW2PCJt+fpKQti/xjSn01Q1iyjOIPrIqjzSpPJ9K/n1W+jQv18tgXiZTIsjb0K407ywsRrtvvhYx+8ih5kqTHsS8ELHL8bJGsZi8VyXWc33sejzn5Q4fSRbEMxBYMqW3UbAYY9qb/HvHQ==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

	public static CMSv2LicenseInfo GetAuthInfoFromLicense(string licensePath)
	{
		return JsonConvert.DeserializeObject<CMSv2LicenseInfo>(License.Verify(File.ReadAllText(licensePath, Encoding.UTF8), "<RSAKeyValue><Modulus>38APfvZbsegYoPS+zmNwNIUM5CbTOFk9Us8EMUE03CgKj6D+7JtLyahEUdGQJAtMYYERmo6QcwKkQo/EgZSwA3+vmisz9cAECEQjUOVCekNAqnikMc299A8TUolGZlpFEq/IjjpAyOzC7EfSGPSJdTGrfCm6i0xEjgWmtGi2zU6Bxi5bH8AGOF+OqK3FIyEYgMyW9NAh+UzIFSxA4gAb8LRNinYxCt7sETq/sG8+doZ8CGcaw4t8MsTjr4y3PUM1IuB3GpERfERd+h6tRhOTlAZ4pqzO9g/7XQlIKyXy0nfGQwxkWMTrKQbXVizZQxeQNOT7d6b/1J7M9sTTWIl/1Q==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>"));
	}

	public static string GetSNFromLicense(string licensePath)
	{
		return JsonConvert.DeserializeObject<CMSv2LicenseInfo>(License.Verify(File.ReadAllText(licensePath, Encoding.UTF8), "<RSAKeyValue><Modulus>38APfvZbsegYoPS+zmNwNIUM5CbTOFk9Us8EMUE03CgKj6D+7JtLyahEUdGQJAtMYYERmo6QcwKkQo/EgZSwA3+vmisz9cAECEQjUOVCekNAqnikMc299A8TUolGZlpFEq/IjjpAyOzC7EfSGPSJdTGrfCm6i0xEjgWmtGi2zU6Bxi5bH8AGOF+OqK3FIyEYgMyW9NAh+UzIFSxA4gAb8LRNinYxCt7sETq/sG8+doZ8CGcaw4t8MsTjr4y3PUM1IuB3GpERfERd+h6tRhOTlAZ4pqzO9g/7XQlIKyXy0nfGQwxkWMTrKQbXVizZQxeQNOT7d6b/1J7M9sTTWIl/1Q==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>"))?.SerialNumber;
	}

	public static int GetPointsFromValue(ulong authValue)
	{
		if (authValue < 0)
		{
			return 0;
		}
		ulong num = authValue & 7;
		if (num <= 5)
		{
			switch ((uint)num)
			{
			case 0u:
				return 512;
			case 1u:
				return 1024;
			case 2u:
				return 3000;
			case 3u:
				return 8000;
			case 4u:
				return 0;
			case 5u:
				return 2000;
			}
		}
		return 0;
	}

	public static ulong GetFullAuthValue()
	{
		return 18446744073709551612uL;
	}

	public static string GetSiotLicense(CMSv2LicenseInfo sourceInfo)
	{
		ulong fullAuthValue = GetFullAuthValue();
		return EncryptLicense(JsonConvert.SerializeObject(new
		{
			serialNumber = sourceInfo.SerialNumber,
			manufacturer = sourceInfo.Manufacturer,
			isPermanent = sourceInfo.IsPermanent,
			expiredTime = sourceInfo.ExpiredTime.ToString("yyyyMMdd235959"),
			moduleAuth = fullAuthValue
		}));
	}

	public static string GetSiotTrialLicense(string sn, DateTime expiredTime, ulong authValue = 0uL)
	{
		return EncryptLicense(JsonConvert.SerializeObject(new
		{
			serialNumber = sn,
			manufacturer = "Trial",
			isPermanent = false,
			expiredTime = expiredTime.ToString("yyyyMMddHHmmss"),
			moduleAuth = authValue
		}));
	}

	public static string GetSiotPermanentLicense(string sn, ulong authValue = 0uL)
	{
		return EncryptLicense(JsonConvert.SerializeObject(new
		{
			serialNumber = sn,
			manufacturer = "CMS",
			isPermanent = true,
			expiredTime = DateTime.Now.ToString("yyyyMMddHHmmss"),
			moduleAuth = authValue
		}));
	}

	private static string EncryptLicense(string source)
	{
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
		((AsymmetricAlgorithm)(object)rSACryptoServiceProvider).FromXmlString("<RSAKeyValue><Modulus>zSLGpqX49FiU8XEp8Bwyilgid0vVJFN/RNCUVb1//OxOl2TReK2+GpEAL9WX1pH9LP7ItF5O0clMuIQkroNOr+m6bsLWNEewVhanrX1ANZQq27CjUMVg4ttW/aTsNyFtKP5xxlx+ycFucZQmPWkxVw7UUHmnVXwMHlPJ2JFHjBX/ubjOr4wwMg0ndeqZxtKCM/ecTnCt/XW2PCJt+fpKQti/xjSn01Q1iyjOIPrIqjzSpPJ9K/n1W+jQv18tgXiZTIsjb0K407ywsRrtvvhYx+8ih5kqTHsS8ELHL8bJGsZi8VyXWc33sejzn5Q4fSRbEMxBYMqW3UbAYY9qb/HvHQ==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>");
		return Convert.ToBase64String(rSACryptoServiceProvider.Encrypt(Encoding.UTF8.GetBytes(source), fOAEP: false));
	}
}
