using Google.Protobuf.Reflection;

namespace CMS.SIOT;

public enum SIOTChangeTagQuality
{
	[OriginalName("Good")]
	Good = 0,
	[OriginalName("NotExist")]
	NotExist = 1,
	[OriginalName("NotFormat")]
	NotFormat = 2,
	[OriginalName("DeviceDisconnect")]
	DeviceDisconnect = 3,
	[OriginalName("Other")]
	Other = 4,
	/// <summary>
	///             枚举不能为负数
	/// </summary>
	[OriginalName("NotInited")]
	NotInited = 9999
}
