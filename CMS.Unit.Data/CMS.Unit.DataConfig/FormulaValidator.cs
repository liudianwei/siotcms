using System.Collections.Generic;
using System.Linq;
using System.Text;
using CMS.Unit.DataConfig.Abstractions;

namespace CMS.Unit.DataConfig;

public class FormulaValidator : IFormulaValidator
{
	private record KeyWord(string Content, TermType KeyType, int Priority = 1);

	private record Phrase(string Content, TermType Type, int x, int y);

	private enum TermType
	{
		Start,
		End,
		Ignore,
		NewLine,
		Word,
		Separator,
		Plus,
		Minus,
		Operator,
		Comparator,
		OpeningParentheses,
		ClosingParentheses,
		OpeningBrackets,
		ClosingBrackets,
		DoubleQuotationMarks,
		Block,
		Dot
	}

	private readonly KeyWord[] keyWords = (from o in new KeyWord[27]
		{
			new KeyWord(" ", TermType.Ignore, 0),
			new KeyWord("\t", TermType.Ignore, 0),
			new KeyWord("\r\n", TermType.NewLine, 0),
			new KeyWord(",", TermType.Separator),
			new KeyWord("+", TermType.Plus),
			new KeyWord("-", TermType.Minus),
			new KeyWord("*", TermType.Operator),
			new KeyWord("/", TermType.Operator),
			new KeyWord("&", TermType.Operator),
			new KeyWord("%", TermType.Operator),
			new KeyWord(">>", TermType.Operator),
			new KeyWord("<<", TermType.Operator),
			new KeyWord("<", TermType.Comparator),
			new KeyWord(">", TermType.Comparator),
			new KeyWord("<=", TermType.Comparator),
			new KeyWord(">=", TermType.Comparator),
			new KeyWord("==", TermType.Comparator),
			new KeyWord("!=", TermType.Comparator),
			new KeyWord("&&", TermType.Comparator),
			new KeyWord("||", TermType.Comparator),
			new KeyWord("=", TermType.Block),
			new KeyWord(".", TermType.Dot),
			new KeyWord("(", TermType.OpeningParentheses),
			new KeyWord(")", TermType.ClosingParentheses),
			new KeyWord("[", TermType.OpeningBrackets),
			new KeyWord("]", TermType.ClosingBrackets),
			new KeyWord("\"", TermType.DoubleQuotationMarks)
		}
		orderby o.Priority descending, o.Content.Length descending
		select o).ToArray();

	public (bool, string) Validate(string? formula)
	{
		List<Phrase> list = Analysis(formula);
		if (!list.Any())
		{
			return (false, "公式不能为空");
		}
		TermType termType = TermType.Ignore;
		Stack<Phrase> stack = new Stack<Phrase>();
		TermType[] source = new TermType[2]
		{
			TermType.Ignore,
			TermType.NewLine
		};
		bool flag = false;
		foreach (Phrase item in list)
		{
			if (item.Type == TermType.DoubleQuotationMarks)
			{
				termType = item.Type;
				flag = !flag;
			}
			if (flag)
			{
				continue;
			}
			TermType type = item.Type;
			switch (termType)
			{
			case TermType.Start:
				switch (type)
				{
				case TermType.End:
					return (false, WarpTips("公式不能为空", item.x, item.y));
				case TermType.Separator:
					return (false, WarpTips("分隔符不能作为起始符", item.x, item.y));
				case TermType.Operator:
					return (false, WarpTips("运算符不能作为起始符", item.x, item.y));
				case TermType.Comparator:
					return (false, WarpTips("比较符不能作为起始符", item.x, item.y));
				case TermType.ClosingParentheses:
				case TermType.ClosingBrackets:
					return (false, WarpTips("右括号不能作为起始符", item.x, item.y));
				case TermType.OpeningParentheses:
				case TermType.OpeningBrackets:
					break;
				case TermType.Block:
					goto IL_0780;
				case TermType.Dot:
					goto IL_085e;
				default:
					goto end_IL_0077;
				}
				goto IL_06ab;
			case TermType.Word:
				switch (type)
				{
				case TermType.Word:
					return (false, WarpTips("连续的变量或函数", item.x, item.y));
				case TermType.OpeningBrackets:
					return (false, WarpTips("变量或函数后不能直接接左中括号", item.x, item.y));
				case TermType.OpeningParentheses:
					break;
				case TermType.ClosingParentheses:
					goto IL_06b8;
				case TermType.ClosingBrackets:
					goto IL_071c;
				case TermType.Block:
					goto IL_0780;
				default:
					goto end_IL_0077;
				}
				goto IL_06ab;
			case TermType.Plus:
				switch (type)
				{
				case TermType.Operator:
					break;
				case TermType.Separator:
					goto IL_055e;
				case TermType.Comparator:
					goto IL_05a8;
				case TermType.ClosingParentheses:
				case TermType.ClosingBrackets:
					goto IL_05cd;
				case TermType.End:
				case TermType.OpeningParentheses:
				case TermType.OpeningBrackets:
					goto IL_06ab;
				case TermType.Block:
					goto IL_0780;
				case TermType.Dot:
					goto IL_08a8;
				default:
					goto end_IL_0077;
				}
				goto IL_04ca;
			case TermType.Minus:
				switch (type)
				{
				case TermType.Operator:
					break;
				case TermType.Separator:
					goto IL_055e;
				case TermType.Comparator:
					goto IL_05a8;
				case TermType.ClosingParentheses:
				case TermType.ClosingBrackets:
					goto IL_05cd;
				case TermType.End:
				case TermType.OpeningParentheses:
				case TermType.OpeningBrackets:
					goto IL_06ab;
				case TermType.Block:
					goto IL_0780;
				case TermType.Dot:
					goto IL_08a8;
				default:
					goto end_IL_0077;
				}
				goto IL_04ca;
			case TermType.Separator:
				switch (type)
				{
				case TermType.Separator:
					break;
				case TermType.Operator:
					return (false, WarpTips("分隔符后不能接运算符", item.x, item.y));
				case TermType.Comparator:
					return (false, WarpTips("分隔符后不能接比较符", item.x, item.y));
				case TermType.ClosingParentheses:
				case TermType.ClosingBrackets:
					return (false, WarpTips("分隔符后不能接右括号", item.x, item.y));
				case TermType.OpeningParentheses:
				case TermType.OpeningBrackets:
					goto IL_06ab;
				case TermType.Block:
					goto IL_0780;
				case TermType.Dot:
					return (false, WarpTips("点号前不能接分隔符", item.x, item.y));
				default:
					goto end_IL_0077;
				}
				goto IL_04ca;
			case TermType.Operator:
				switch (type)
				{
				case TermType.Separator:
					break;
				case TermType.Plus:
				case TermType.Minus:
				case TermType.Operator:
					return (false, WarpTips("连续的运算符", item.x, item.y));
				case TermType.Comparator:
					goto IL_05a8;
				case TermType.ClosingParentheses:
				case TermType.ClosingBrackets:
					goto IL_05cd;
				case TermType.OpeningParentheses:
				case TermType.OpeningBrackets:
					goto IL_06ab;
				case TermType.Block:
					goto IL_0780;
				case TermType.Dot:
					goto IL_08a8;
				default:
					goto end_IL_0077;
				}
				goto IL_055e;
			case TermType.Comparator:
				switch (type)
				{
				case TermType.Separator:
					return (false, WarpTips("比较符后不能接分隔符", item.x, item.y));
				case TermType.Operator:
					return (false, WarpTips("比较符后不能接运算符", item.x, item.y));
				case TermType.Comparator:
					return (false, WarpTips("连续的比较符", item.x, item.y));
				case TermType.ClosingParentheses:
				case TermType.ClosingBrackets:
					return (false, WarpTips("比较符后不能接右括号", item.x, item.y));
				case TermType.OpeningParentheses:
				case TermType.OpeningBrackets:
					break;
				case TermType.Block:
					goto IL_0780;
				case TermType.Dot:
					goto IL_08a8;
				default:
					goto end_IL_0077;
				}
				goto IL_06ab;
			case TermType.ClosingParentheses:
				if (type == TermType.Word)
				{
					goto IL_0686;
				}
				if (type != TermType.OpeningParentheses && type != TermType.OpeningBrackets)
				{
					goto IL_02c2;
				}
				goto IL_06ab;
			case TermType.ClosingBrackets:
				if (type == TermType.Word)
				{
					goto IL_0686;
				}
				if (type != TermType.OpeningParentheses && type != TermType.OpeningBrackets)
				{
					goto IL_02c2;
				}
				goto IL_06ab;
			case TermType.OpeningParentheses:
				switch (type)
				{
				case TermType.End:
				case TermType.OpeningParentheses:
				case TermType.OpeningBrackets:
					break;
				case TermType.ClosingParentheses:
					goto IL_06b8;
				case TermType.ClosingBrackets:
					goto IL_071c;
				case TermType.Block:
					goto IL_0780;
				case TermType.Dot:
					goto IL_08cd;
				default:
					goto end_IL_0077;
				}
				goto IL_06ab;
			default:
				{
					switch (type)
					{
					case TermType.OpeningParentheses:
					case TermType.OpeningBrackets:
						goto IL_06ab;
					case TermType.ClosingParentheses:
						goto IL_06b8;
					case TermType.ClosingBrackets:
						goto IL_071c;
					case TermType.Block:
						goto IL_0780;
					}
					switch (termType)
					{
					case TermType.Dot:
						break;
					case TermType.NewLine:
						goto IL_03ab;
					case TermType.OpeningBrackets:
						goto IL_03b9;
					case TermType.Block:
						goto IL_0780;
					default:
						goto end_IL_0077;
					}
					switch (type)
					{
					case TermType.Dot:
						return (false, WarpTips("点号后不能接点号", item.x, item.y));
					case TermType.End:
					case TermType.NewLine:
						return (false, WarpTips("点号不能作为结束符", item.x, item.y));
					case TermType.Separator:
						return (false, WarpTips("点号后不能接分隔符", item.x, item.y));
					case TermType.Plus:
					case TermType.Minus:
					case TermType.Operator:
					case TermType.Comparator:
						return (false, WarpTips("点号后不能接运算符", item.x, item.y));
					case TermType.DoubleQuotationMarks:
						return (false, WarpTips("点号后不能接双引号", item.x, item.y));
					}
					break;
				}
				IL_04ca:
				return (false, WarpTips("连续的分隔符", item.x, item.y));
				IL_03b9:
				if (type != TermType.Dot)
				{
					break;
				}
				goto IL_08cd;
				IL_03ab:
				if (type != TermType.Dot)
				{
					break;
				}
				goto IL_085e;
				IL_08cd:
				return (false, WarpTips("点号前不能接左括号", item.x, item.y));
				IL_071c:
				if (stack.Count == 0)
				{
					return (false, WarpTips("中括号数量不匹配", item.x, item.y));
				}
				if (stack.Pop().Type != TermType.OpeningBrackets)
				{
					return (false, WarpTips("中括号不匹配", item.x, item.y));
				}
				break;
				IL_0780:
				return (false, WarpTips("不允许使用=，相等比较请使用==", item.x, item.y));
				IL_06ab:
				stack.Push(item);
				break;
				IL_02c2:
				if (type == TermType.ClosingParentheses)
				{
					goto IL_06b8;
				}
				if (type == TermType.ClosingBrackets)
				{
					goto IL_071c;
				}
				if (type != TermType.Block)
				{
					break;
				}
				goto IL_0780;
				IL_06b8:
				if (stack.Count == 0)
				{
					return (false, WarpTips("括号数量不匹配", item.x, item.y));
				}
				if (stack.Pop().Type != TermType.OpeningParentheses)
				{
					return (false, WarpTips("括号不匹配", item.x, item.y));
				}
				break;
				IL_085e:
				return (false, WarpTips("点号不能作为起始符", item.x, item.y));
				IL_0686:
				return (false, WarpTips("右括号后不能接变量或函数", item.x, item.y));
				IL_08a8:
				return (false, WarpTips("点号前不能接运算符", item.x, item.y));
				IL_05cd:
				return (false, WarpTips("运算符后不能接右括号", item.x, item.y));
				IL_05a8:
				return (false, WarpTips("运算符后不能接比较符", item.x, item.y));
				IL_055e:
				return (false, WarpTips("运算符后不能接分割符", item.x, item.y));
				end_IL_0077:
				break;
			}
			if (!Enumerable.Contains(source, item.Type))
			{
				termType = item.Type;
			}
		}
		if (stack.Count > 0)
		{
			Phrase phrase = stack.Peek();
			return (false, WarpTips("括号数量不匹配", phrase.x, phrase.y));
		}
		return (true, string.Empty);
	}

	private List<Phrase> Analysis(string? formula)
	{
		List<Phrase> list = new List<Phrase>();
		if (string.IsNullOrWhiteSpace(formula))
		{
			return list;
		}
		list.Add(new Phrase(string.Empty, TermType.Start, 1, 1));
		StringBuilder stringBuilder = new StringBuilder();
		int num = 1;
		int num2 = 1;
		int num3 = 0;
		while (num3 < formula.Length)
		{
			stringBuilder.Append(formula[num3]);
			KeyWord[] array = keyWords;
			foreach (KeyWord keyWord in array)
			{
				if (!keyWord.Content.StartsWith(formula[num3]))
				{
					continue;
				}
				int length = keyWord.Content.Length;
				int num4 = num3 + length;
				if (num4 > formula.Length)
				{
					continue;
				}
				int num5 = num3;
				string text = formula.Substring(num5, num4 - num5);
				if (keyWord.Content.Equals(text))
				{
					if (--stringBuilder.Length > 0)
					{
						list.Add(new Phrase(stringBuilder.ToString(), TermType.Word, num - stringBuilder.Length, num2));
						stringBuilder.Clear();
					}
					list.Add(new Phrase(text, keyWord.KeyType, num, num2));
					num3 = num4 - 1;
					if (keyWord.KeyType == TermType.NewLine)
					{
						num = 0;
						num2++;
					}
					else
					{
						num = num + keyWord.Content.Length - 1;
					}
					break;
				}
			}
			num3++;
			num++;
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(new Phrase(stringBuilder.ToString(), TermType.Word, num - stringBuilder.Length, num2));
		}
		list.Add(new Phrase(string.Empty, TermType.End, num - 1, num2));
		return list;
	}

	private static string WarpTips(string tip, int x, int y)
	{
		return $"公式不合法，{tip}，位置[{y},{x}]";
	}
}
