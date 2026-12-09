using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CMS.DataPersistence.TranslationMethods;
using DatabaseSchemaReader.DataSchema;
using DynamicExpresso;
using FastBIRe;

namespace CMS.Unit.Data;

public class ExpressionReplement
{
	private static readonly Regex leftQutoRegex = new Regex("(?<![a-zA-Z])\\(", RegexOptions.Compiled);

	public Interpreter Interpreter { get; }

	public FunctionMapper FunctionMapper { get; }

	public TranslationMethods TranslationMethods { get; }

	private ExpressionReplement(Interpreter interpreter, FunctionMapper functionMapper, TranslationMethods translationMethods)
	{
		Interpreter = interpreter;
		FunctionMapper = functionMapper;
		TranslationMethods = translationMethods;
	}

	public static ExpressionReplement Create(SqlType sqlType)
	{
		Interpreter interpreter = new Interpreter();
		interpreter.SetDefaultNumberType(DefaultNumberType.Decimal);
		FunctionMapper functionMapper = new FunctionMapper(sqlType);
		TranslationMethods translationMethods = new TranslationMethods(functionMapper);
		interpreter.SetVariable("this", translationMethods);
		return new ExpressionReplement(interpreter, functionMapper, translationMethods);
	}

	public void SetColumns(IReadOnlyList<ExpressionReplementItem> columnDefine)
	{
		foreach (ExpressionReplementItem item in columnDefine)
		{
			Interpreter.SetVariable(item.Field, new Fun(item.Raw, TranslationMethods));
		}
	}

	public void SetColumns(IReadOnlyList<SourceTableColumnDefine> columnDefine)
	{
		foreach (SourceTableColumnDefine item in columnDefine)
		{
			Interpreter.SetVariable(item.DestColumn.Field, new Fun(item.Raw, TranslationMethods));
		}
	}

	public void ReplaceFormual(IReadOnlyList<ExpressionReplementItem> columnDefine)
	{
		for (int i = 0; i < columnDefine.Count; i++)
		{
			ExpressionReplementItem expressionReplementItem = columnDefine[i];
			expressionReplementItem.Replaced = Interpreter.Eval(expressionReplementItem.Raw)?.ToString();
			Interpreter.SetVariable(expressionReplementItem.Field, new Fun(expressionReplementItem.Replaced, TranslationMethods));
		}
	}

	public void ReplaceFormual(IReadOnlyList<SourceTableColumnDefine> columnDefine)
	{
		foreach (SourceTableColumnDefine item in columnDefine.Where((SourceTableColumnDefine x) => x.Method == ToRawMethod.Unknow).ToList())
		{
			string raw = item.Raw;
			raw = leftQutoRegex.Replace(raw, "BRACKET(");
			item.Raw = Interpreter.Eval(raw)?.ToString();
			item.RawFormat = item.Raw;
			Interpreter.SetVariable(item.DestColumn.Field, new Fun("(" + item.Raw + ")", TranslationMethods));
		}
	}
}
