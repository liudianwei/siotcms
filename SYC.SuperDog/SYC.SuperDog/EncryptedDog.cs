using System;
using System.Text;
using SuperDog;

namespace SYC.SuperDog;

public class EncryptedDog : IDisposable
{
	private Dog? dog;

	private const int FeatureID = 19110;

	private const int SnFileId = 19110;

	private const int LicenseFileId = 20239;

	private const int HeartFileId = 65524;

	private const string DefaultScope = "<dogscope />";

	private const string VendorCode = "qHUAfdz0MapNv4qgw24psrzcUTNPdjwYveN0v1pFm3QMlQjcCHVfBRu8ILSp7ZUfIyEqgFjfDZmlgOD/ZwDGrQgw1w6neTYra/TBq7dyOxLaOJ9FUXkEpyFlbJs4zfpqgoocSdkkgNXp9Ebhk4Li+R7It5XwgiAXFG09JH9uIU77waRUzHQMGrmSiLrpyMZLyI0HmsYZIGDwa44PU014Cfom2PZv4xKG8HV37xQahVpDPwfgmZcv+IYrQu/ALmWstsTCbhkbgqUISvXmRNjnICQXn97crcATCeb7FpHkciGLwgcFLF+Sq8ye1+hGM9r4jSN34EinYK25GVmzGCenGv7tU9nr4+QfuAKDGQ807PCHGlQRCeUNvawuqUEZ6kQYIZpsD8RlZPb3FqYgn34rLV0B8fBFFh11i7l/L8sEO0KylDAIkyZj07QvrXN0BaiVfj+E3Ttlzhuq91hAQ64vATf0L0RkHxWbU8FhILdQgptMF3wY6MNOnLIkNRXKlk4DDF+jj+y+53RQHsS6BUOG2+yeGcKLRv2rZ8vlMNABMdl9imxETkB5oohS85wk2FrjV4opAkh+kh/6spCxaoqCFLb/vKSnFVdhjI3DPaiaEiyuLvJInnoFRnR1BYCokfSU0woh+v+GGcdhCBziC0kzl57raqwu9AG8cp2BF61rkbwctuHIYZzTzgSShTOOxV86TddB97huyMCBaFndywhykT4LfWzpMidjnRsH8PDCDEl5eR56I7MuhVO2FytsF2E/CwygRDbuuRRlmhdBwe9hnQRMWUirTShpiGBhRmozErdK1iYjPlPjbeZ/tQjoEP8eaE7B2mZIpnIgSq7rjGC88Z6UDBj/nXftQiQlYp6VTh21dnfDeNJqtyKKucjyXtk+84gz164hdbW1tpkx1Y48uyOR+dptIzitlv3qFtLkAS0I2XW7x4lqqPXNGqGqbwagpr4pI9lz5LxzGio7uqW89A==";

	public EncryptedDog()
	{
		dog = new Dog(new DogFeature(DogFeature.FromFeature(19110).Feature));
		LoginEncryptedDog(out string _);
	}

	public bool LoginEncryptedDog(out string? argInfo)
	{
		argInfo = null;
		if (dog != null && !dog.IsLoggedIn())
		{
			DogStatus dogStatus = dog.Login("qHUAfdz0MapNv4qgw24psrzcUTNPdjwYveN0v1pFm3QMlQjcCHVfBRu8ILSp7ZUfIyEqgFjfDZmlgOD/ZwDGrQgw1w6neTYra/TBq7dyOxLaOJ9FUXkEpyFlbJs4zfpqgoocSdkkgNXp9Ebhk4Li+R7It5XwgiAXFG09JH9uIU77waRUzHQMGrmSiLrpyMZLyI0HmsYZIGDwa44PU014Cfom2PZv4xKG8HV37xQahVpDPwfgmZcv+IYrQu/ALmWstsTCbhkbgqUISvXmRNjnICQXn97crcATCeb7FpHkciGLwgcFLF+Sq8ye1+hGM9r4jSN34EinYK25GVmzGCenGv7tU9nr4+QfuAKDGQ807PCHGlQRCeUNvawuqUEZ6kQYIZpsD8RlZPb3FqYgn34rLV0B8fBFFh11i7l/L8sEO0KylDAIkyZj07QvrXN0BaiVfj+E3Ttlzhuq91hAQ64vATf0L0RkHxWbU8FhILdQgptMF3wY6MNOnLIkNRXKlk4DDF+jj+y+53RQHsS6BUOG2+yeGcKLRv2rZ8vlMNABMdl9imxETkB5oohS85wk2FrjV4opAkh+kh/6spCxaoqCFLb/vKSnFVdhjI3DPaiaEiyuLvJInnoFRnR1BYCokfSU0woh+v+GGcdhCBziC0kzl57raqwu9AG8cp2BF61rkbwctuHIYZzTzgSShTOOxV86TddB97huyMCBaFndywhykT4LfWzpMidjnRsH8PDCDEl5eR56I7MuhVO2FytsF2E/CwygRDbuuRRlmhdBwe9hnQRMWUirTShpiGBhRmozErdK1iYjPlPjbeZ/tQjoEP8eaE7B2mZIpnIgSq7rjGC88Z6UDBj/nXftQiQlYp6VTh21dnfDeNJqtyKKucjyXtk+84gz164hdbW1tpkx1Y48uyOR+dptIzitlv3qFtLkAS0I2XW7x4lqqPXNGqGqbwagpr4pI9lz5LxzGio7uqW89A==", "<dogscope />");
			if (dogStatus == DogStatus.StatusOk)
			{
				return true;
			}
			argInfo = dogStatus.ToString();
		}
		return false;
	}

	public static bool CheckEncryptedDogStatus()
	{
		using EncryptedDog encryptedDog = new EncryptedDog();
		string argInfo;
		return encryptedDog.CheckEncryptedDogStatus(out argInfo);
	}

	private bool CheckEncryptedDogStatus(out string argInfo)
	{
		LoginEncryptedDog(out string _);
		argInfo = "Unknow";
		Dog? dog = this.dog;
		if ((object)dog == null || !dog.IsLoggedIn())
		{
			argInfo = "DogNotLogin";
			return false;
		}
		DogFile file = this.dog.GetFile(65524);
		if (!file.IsLoggedIn())
		{
			argInfo = "DogNotLogin";
			return false;
		}
		int size = 0;
		DogStatus dogStatus = file.FileSize(ref size);
		if (dogStatus == DogStatus.StatusOk)
		{
			return true;
		}
		argInfo = dogStatus.ToString();
		return false;
	}

	public static EncryptedDogContent? GetEncryptedDogContent()
	{
		using EncryptedDog encryptedDog = new EncryptedDog();
		DogStatus status;
		return encryptedDog.EncryptedDogContent(out status);
	}

	public static EncryptedDogContent? GetEncryptedDogContent(out DogStatus status)
	{
		using EncryptedDog encryptedDog = new EncryptedDog();
		return encryptedDog.EncryptedDogContent(out status);
	}

	private string? Read(int id)
	{
		if (dog == null)
		{
			return null;
		}
		DogFile file = dog.GetFile(id);
		if (!file.IsLoggedIn())
		{
			return null;
		}
		int size = 0;
		if (file.FileSize(ref size) != DogStatus.StatusOk)
		{
			return null;
		}
		if (size > 0)
		{
			byte[] array = new byte[size];
			if (file.Read(array, 0, size) != DogStatus.StatusOk)
			{
				return null;
			}
			return Encoding.UTF8.GetString(array);
		}
		return null;
	}

	private EncryptedDogContent? EncryptedDogContent(out DogStatus status)
	{
		LoginEncryptedDog(out string _);
		status = DogStatus.UnknownVcode;
		Dog? dog = this.dog;
		if ((object)dog == null || !dog.IsLoggedIn())
		{
			return null;
		}
		string sN = Read(19110);
		string license = Read(20239);
		return new EncryptedDogContent
		{
			License = license,
			SN = sN
		};
	}

	public static bool GetEncryptedDogTime(out DateTime? argDt, out string? argInfo)
	{
		using EncryptedDog encryptedDog = new EncryptedDog();
		return encryptedDog.EncryptedDogTime(out argDt, out argInfo);
	}

	private bool EncryptedDogTime(out DateTime? argDt, out string? argInfo)
	{
		LoginEncryptedDog(out string _);
		argInfo = null;
		argDt = null;
		if (dog != null)
		{
			DateTime time = DateTime.Now;
			DogStatus time2 = dog.GetTime(ref time);
			if (time2 == DogStatus.StatusOk)
			{
				argDt = time;
				return true;
			}
			argInfo = time2.ToString();
		}
		return false;
	}

	public void Dispose()
	{
		if (dog != null)
		{
			dog.Dispose();
			dog = null;
		}
	}
}
