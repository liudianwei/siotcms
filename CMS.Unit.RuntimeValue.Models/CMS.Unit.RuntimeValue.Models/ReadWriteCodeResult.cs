namespace CMS.Unit.RuntimeValue.Models;

public enum ReadWriteCodeResult : sbyte
{
	NotInited = -1,
	Success = 0,
	PartSuccess = 1,
	Fail = 2,
	Other = 4
}
