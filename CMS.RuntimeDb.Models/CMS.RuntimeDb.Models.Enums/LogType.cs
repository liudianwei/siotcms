namespace CMS.RuntimeDb.Models.Enums;

public enum LogType : byte
{
	Login,
	Logout,
	WriteTag,
	ReadTag,
	Add,
	Modify,
	Delete,
	ResetPassword,
	AuthSetting,
	Apply,
	Lock,
	Unlock,
	Import,
	Export
}
