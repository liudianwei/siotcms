using System;
using DynamicExpresso;
using DynamicExpresso.Exceptions;

namespace CMS.Framework.Expression;

public class DynamicExpressoExpressionValidator
{
	public static ExpressionVerifyResult Verify(Interpreter interpreter, string expression, Type returnType, params Parameter[] parameters)
	{
		try
		{
			interpreter.Parse(expression, parameters);
		}
		catch (NoApplicableMethodException ex)
		{
			return ExpressionVerifyResult.Fail(ExpressionVerifyErrorType.MethodError, "函数" + ex.MethodName + "参数错误");
		}
		catch (ParseException)
		{
			return ExpressionVerifyResult.Fail(ExpressionVerifyErrorType.SyntaxError, "语法错误");
		}
		catch (Exception ex3)
		{
			return ExpressionVerifyResult.Fail(ExpressionVerifyErrorType.Unknow, "语法错误，" + ex3.Message);
		}
		try
		{
			interpreter.Parse(expression, returnType, parameters);
		}
		catch (ParseException)
		{
			return ExpressionVerifyResult.Fail(ExpressionVerifyErrorType.ReturnTypeMismatch, "表达式值与类型不匹配");
		}
		catch (Exception ex5)
		{
			return ExpressionVerifyResult.Fail(ExpressionVerifyErrorType.Unknow, "表达式值错误，" + ex5.Message);
		}
		return ExpressionVerifyResult.Pass();
	}
}
