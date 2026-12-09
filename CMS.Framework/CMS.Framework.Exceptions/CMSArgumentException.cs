using System;

namespace CMS.Framework.Exceptions;

public sealed class CMSArgumentException : ArgumentException
{
	public CMSArgumentException(string message)
		: base(message)
	{
	}
}
