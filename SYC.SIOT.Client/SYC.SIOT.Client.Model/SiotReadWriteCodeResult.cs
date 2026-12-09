namespace SYC.SIOT.Client.Model;

public enum SiotReadWriteCodeResult : sbyte
{
	NotInited = -1,
	Success = 0,
	PartSuccess = 1,
	Fail = 2,
	Other = 4
}
