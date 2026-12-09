namespace CMS.Framework.Expression;

public record ExpressionVerifyResult
{
	public bool Success { get; init; }

	public ExpressionVerifyErrorType? ErrorType { get; init; }

	public string? ErrorMessage { get; init; }

	public static ExpressionVerifyResult Pass()
	{
		return new ExpressionVerifyResult
		{
			Success = true
		};
	}

	public static ExpressionVerifyResult Fail(ExpressionVerifyErrorType type, string message)
	{
		return new ExpressionVerifyResult
		{
			Success = false,
			ErrorType = type,
			ErrorMessage = message
		};
	}
}
