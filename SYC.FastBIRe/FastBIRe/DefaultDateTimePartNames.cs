using System.Collections.Generic;

namespace FastBIRe;

public static class DefaultDateTimePartNames
{
	public const string SystemPrefx = "__$";

	public const string Year = "_year";

	public const string Month = "_month";

	public const string Day = "_day";

	public const string Hour = "_hour";

	public const string Minute = "_minute";

	public const string Quarter = "_quarter";

	public const string Week = "_week";

	public static string CombineField(string field, string part)
	{
		return "__$" + field + part;
	}

	public static IReadOnlyList<KeyValuePair<string, ToRawMethod>> GetDatePartNames(string field)
	{
		return new KeyValuePair<string, ToRawMethod>[7]
		{
			new KeyValuePair<string, ToRawMethod>(CombineField(field, "_year"), ToRawMethod.Year),
			new KeyValuePair<string, ToRawMethod>(CombineField(field, "_month"), ToRawMethod.Month),
			new KeyValuePair<string, ToRawMethod>(CombineField(field, "_day"), ToRawMethod.Day),
			new KeyValuePair<string, ToRawMethod>(CombineField(field, "_hour"), ToRawMethod.Hour),
			new KeyValuePair<string, ToRawMethod>(CombineField(field, "_minute"), ToRawMethod.Minute),
			new KeyValuePair<string, ToRawMethod>(CombineField(field, "_quarter"), ToRawMethod.Quarter),
			new KeyValuePair<string, ToRawMethod>(CombineField(field, "_week"), ToRawMethod.Week)
		};
	}

	public static string GetField(ToRawMethod method, string field, out bool ok)
	{
		ok = true;
		switch (method)
		{
		case ToRawMethod.Year:
			return CombineField(field, "_year");
		case ToRawMethod.Month:
			return CombineField(field, "_month");
		case ToRawMethod.Day:
			return CombineField(field, "_day");
		case ToRawMethod.Hour:
			return CombineField(field, "_hour");
		case ToRawMethod.Minute:
			return CombineField(field, "_minute");
		case ToRawMethod.Quarter:
			return CombineField(field, "_quarter");
		case ToRawMethod.Week:
			return CombineField(field, "_week");
		default:
			ok = false;
			return field;
		}
	}
}
