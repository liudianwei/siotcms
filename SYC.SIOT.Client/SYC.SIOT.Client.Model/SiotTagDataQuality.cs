namespace SYC.SIOT.Client.Model;

public enum SiotTagDataQuality : sbyte
{
	NotInited = -1,
	Good,
	NotExist,
	NotFormat,
	DeviceDisconnect,
	Other
}
