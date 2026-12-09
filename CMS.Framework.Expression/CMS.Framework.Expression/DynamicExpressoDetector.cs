using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DynamicExpresso;

namespace CMS.Framework.Expression;

public class DynamicExpressoDetector
{
	private readonly IReadOnlyDictionary<string, Identifier> _identifiers;

	private readonly IReadOnlyDictionary<string, ReferenceType> _knownTypes;

	private static readonly string[] ReservedKeywords = new string[5] { "as", "is", "new", "typeof", "default" };

	private static readonly Regex IdentifiersDetectionRegex = new Regex("(?<id>@?[\\p{L}\\p{Nl}_][\\p{L}\\p{Nl}\\p{Nd}\\p{Mn}\\p{Mc}\\p{Pc}\\p{Cf}_]*)", RegexOptions.Compiled);

	private static readonly Regex StringDetectionRegex = new Regex("(?<!\\\\)?\".*?(?<!\\\\)\"", RegexOptions.Compiled);

	private static readonly Regex CharDetectionRegex = new Regex("(?<!\\\\)?'.{1,2}?(?<!\\\\)'", RegexOptions.Compiled);

	public DynamicExpressoDetector(IReadOnlyDictionary<string, Identifier> identifiers, IReadOnlyDictionary<string, ReferenceType> knownTypes)
	{
		_identifiers = identifiers;
		_knownTypes = knownTypes;
	}

	public IdentifiersInfo DetectIdentifiers(string expression)
	{
		expression = PrepareExpression(expression);
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<Identifier> hashSet2 = new HashSet<Identifier>();
		HashSet<ReferenceType> hashSet3 = new HashSet<ReferenceType>();
		foreach (Match item in IdentifiersDetectionRegex.Matches(expression))
		{
			Group obj = item.Groups["id"];
			string value = obj.Value;
			if (!IsReservedKeyword(value) && (obj.Index <= 0 || expression[obj.Index - 1] != '.'))
			{
				ReferenceType value3;
				if (_identifiers.TryGetValue(value, out Identifier value2))
				{
					hashSet2.Add(value2);
				}
				else if (_knownTypes.TryGetValue(value, out value3))
				{
					hashSet3.Add(value3);
				}
				else
				{
					hashSet.Add(value);
				}
			}
		}
		return new IdentifiersInfo(hashSet, hashSet2, hashSet3);
	}

	private static string PrepareExpression(string expression)
	{
		expression = expression ?? string.Empty;
		expression = RemoveStringLiterals(expression);
		expression = RemoveCharLiterals(expression);
		return expression;
	}

	private static string RemoveStringLiterals(string expression)
	{
		return StringDetectionRegex.Replace(expression, "");
	}

	private static string RemoveCharLiterals(string expression)
	{
		return CharDetectionRegex.Replace(expression, "");
	}

	private bool IsReservedKeyword(string identifier)
	{
		return Enumerable.Contains(ReservedKeywords, identifier);
	}
}
