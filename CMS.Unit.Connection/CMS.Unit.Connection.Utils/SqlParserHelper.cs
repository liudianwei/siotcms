using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Abstractions;
using SqlParser;
using SqlParser.Ast;

namespace CMS.Unit.Connection.Utils;

public class SqlParserHelper
{
	public const string ParameterPrefix = "@Parameter";

	public static async Task<IDictionary<string, object?>> CreateParameters(List<string> expressions, IExpressionExecutor expressionExecutor)
	{
		Dictionary<string, object?> parameters = new Dictionary<string, object>();
		for (int i = 0; i < expressions.Count; i++)
		{
			string expression = expressions[i];
			string parameterName = $"{"@Parameter"}{i}";
			parameters.Add(parameterName, await expressionExecutor.ExecuteAsync(expression).ConfigureAwait(continueOnCapturedContext: false));
		}
		return parameters;
	}

	public static string ToLimitSql(Query query, int limitCount, bool topSpecified, out List<string> expressions)
	{
		expressions = new List<string>();
		SqlTextWriter sqlTextWriter = new SqlTextWriter(new StringBuilder());
		ToSqlWithSufSpace(query.With, sqlTextWriter);
		WriteSetExpression(query.Body, sqlTextWriter, limitCount, topSpecified, expressions);
		ToSqlWithPrefix(query.OrderBy, sqlTextWriter, " ORDER BY ");
		if (!topSpecified)
		{
			WriteLimit(query.Limit, sqlTextWriter, limitCount);
		}
		ToSqlWithPrefix(query.Offset, sqlTextWriter);
		ToSqlWithPrefix(query.Fetch, sqlTextWriter);
		ToSqlWithPrefix(query.Locks, sqlTextWriter);
		ToSqlWithPrefix(query.LimitBy, sqlTextWriter);
		ToSqlWithPrefix(query.ForClause, sqlTextWriter);
		return sqlTextWriter.ToString();
	}

	private static void WriteSetExpression(SetExpression setExpression, SqlTextWriter writer, int limitCount, bool topSpecified, List<string> cmsExpressions)
	{
		if (setExpression is SetExpression.SelectExpression selectExpression)
		{
			WriteSelect(selectExpression.Select, writer, limitCount, topSpecified, cmsExpressions);
			return;
		}
		if (setExpression is SetExpression.SetOperation setOperation)
		{
			WriteSetExpression(setOperation.Left, writer, limitCount, topSpecified, cmsExpressions);
			writer.Write(" ");
			writer.Write(setOperation.Op.ToString().ToUpper());
			if (setOperation.SetQuantifier == SetQuantifier.All)
			{
				writer.Write(" ALL");
			}
			writer.Write(" ");
			WriteSetExpression(setOperation.Right, writer, limitCount, topSpecified, cmsExpressions);
			return;
		}
		throw new NotSupportedException(setExpression.ToString());
	}

	private static void WriteSelect(Select select, SqlTextWriter writer, int limitCount, bool topSpecified, List<string> cmsExpressions)
	{
		writer.Write("SELECT");
		ToSqlWithPrefix(select.Distinct, writer);
		if (topSpecified)
		{
			WriteTop(select.Top, writer, limitCount);
		}
		ToSqlWithPrefix(select.Projection, writer);
		if (select.From != null)
		{
			writer.Write(" FROM ");
			ToSql(select.From, writer);
		}
		ToSql(select.LateralViews, writer);
		WriteSelectionAndFindExpressions(select.Selection, writer, cmsExpressions);
		ToSqlWithPrefix(select.GroupBy, writer);
		ToSqlWithPrefix(select.Having, writer, " HAVING ");
	}

	private static void WriteSelectionAndFindExpressions(Expression? selection, SqlTextWriter writer, List<string> cmsExpressions)
	{
		if (selection == null)
		{
			return;
		}
		SearchCmsExpressions(selection, cmsExpressions);
		writer.Write(" WHERE ");
		if (cmsExpressions.Count == 0)
		{
			ToSql(selection, writer);
			return;
		}
		string text = selection.ToSql();
		for (int i = 0; i < cmsExpressions.Count; i++)
		{
			string oldValue = "'{" + cmsExpressions.ElementAt(i) + "}'";
			string newValue = $"{"@Parameter"}{i}";
			text = text.Replace(oldValue, newValue);
		}
		writer.Write(text);
	}

	private static void SearchCmsExpressions(Expression expression, List<string> cmsExpressions)
	{
		if (expression is Expression.BinaryOp binaryOp)
		{
			SearchCmsExpressions(binaryOp.Left, cmsExpressions);
			SearchCmsExpressions(binaryOp.Right, cmsExpressions);
		}
		else if (expression is Expression.Nested nested)
		{
			SearchCmsExpressions(nested.Expression, cmsExpressions);
		}
		else if (expression is Expression.LiteralValue literalValue)
		{
			if (literalValue.Value is Value.SingleQuotedString singleQuotedString)
			{
				string value = singleQuotedString.Value;
				if (value.StartsWith('{') && value.EndsWith('}') && value.Length > 2)
				{
					cmsExpressions.Add(value.Substring(1, value.Length - 2));
				}
			}
		}
		else
		{
			if (expression is Expression.Function function)
			{
				if (function.Args == null || function.Args.Count <= 0)
				{
					return;
				}
				{
					foreach (FunctionArg arg in function.Args)
					{
						if (arg is FunctionArg.Unnamed unnamed)
						{
							SearchCmsExpressions(unnamed.FunctionArgExpression, cmsExpressions);
						}
					}
					return;
				}
			}
			if (expression is Expression.Like like)
			{
				SearchCmsExpressions(like.Pattern, cmsExpressions);
			}
			else if (expression is Expression.Interval interval)
			{
				SearchCmsExpressions(interval.Value, cmsExpressions);
			}
		}
	}

	private static void SearchCmsExpressions(FunctionArgExpression expression, List<string> cmsExpressions)
	{
		if (expression is FunctionArgExpression.FunctionExpression functionExpression)
		{
			SearchCmsExpressions(functionExpression.Expression, cmsExpressions);
		}
	}

	private static void WriteTop(Top? top, SqlTextWriter writer, int limitCount)
	{
		int result;
		if (limitCount <= 0)
		{
			if (!(top == null))
			{
				ToSqlWithPrefix(top, writer);
			}
		}
		else if (top == null)
		{
			writer.Write(" TOP ");
			writer.Write(limitCount);
		}
		else if (int.TryParse((top.Quantity as TopQuantity.Constant).Quantity.ToString(), out result) && result < limitCount)
		{
			ToSqlWithPrefix(top, writer);
		}
		else
		{
			writer.Write(" TOP ");
			writer.Write(limitCount);
		}
	}

	private static void WriteLimit(Expression? limit, SqlTextWriter writer, int limitCount)
	{
		if (limitCount <= 0)
		{
			if (!(limit == null))
			{
				ToSqlWithPrefix(limit, writer, " LIMIT ");
			}
		}
		else if (limit == null)
		{
			writer.Write(" LIMIT ");
			writer.Write(limitCount);
		}
		else if (limit is Expression.LiteralValue { Value: Value.Number value })
		{
			if (int.Parse(value.Value) < limitCount)
			{
				ToSqlWithPrefix(limit, writer, " LIMIT ");
				return;
			}
			writer.Write(" LIMIT ");
			writer.Write(limitCount);
		}
		else
		{
			writer.Write(" LIMIT ");
			writer.Write(limitCount);
		}
	}

	private static void ToSql(IWriteSql? e, SqlTextWriter writer)
	{
		e?.ToSql(writer);
	}

	private static void ToSqlWithPrefix(IWriteSql? e, SqlTextWriter writer, string prefix = " ")
	{
		if (e != null)
		{
			writer.Write(prefix);
			e.ToSql(writer);
		}
	}

	private static void ToSqlWithSufSpace(IWriteSql? e, SqlTextWriter writer)
	{
		if (e != null)
		{
			e.ToSql(writer);
			writer.Write(' ');
		}
	}
}
