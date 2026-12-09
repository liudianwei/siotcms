using System;

namespace CMS.Framework.Login;

[Flags]
public enum UserLoginResultTypes
{
	Succeed = 0,
	NoSuchUser = 1,
	PasswordError = 2,
	FailDecryptPassword = NoSuchUser | PasswordError,
	NoLoginRule = 4
}
