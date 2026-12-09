using System;
using System.Linq;

namespace CMS.Unit.Trend;

public class MySmartException : Exception
{
	private string _message = string.Empty;

	public string LanguageKey { get; set; }

	public object[] Args { get; set; }

	public override string Message => _message;

	public MySmartException(EExceptionType type, params object?[] args)
		: this(type.ToString(), args)
	{
	}

	public MySmartException(string languageKey, params object?[] args)
	{
		LanguageKey = languageKey;
		object[] args2 = args.Select((object e) => e?.ToString() ?? string.Empty).ToArray();
		Args = args2;
	}

	public void SetMessage(string value)
	{
		_message = value;
	}
}
