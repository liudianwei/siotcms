namespace SYC.SIOT.Client.Model;

public enum SioSubscribeCodeResult : sbyte
{
	NotInited = -1,
	Success,
	NotExist,
	Repeat,
	Exception
}
