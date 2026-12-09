using System;

namespace CMS.Framework.Login;

public readonly struct CheckPasswordResult<TUser>(Exception? exception, UserLoginResultTypes resultTypes, CheckPasswordContext<TUser>? context) where TUser : class
{
	public readonly Exception? Exception = exception;

	public readonly UserLoginResultTypes ResultTypes = resultTypes;

	public readonly CheckPasswordContext<TUser>? Context = context;
}
