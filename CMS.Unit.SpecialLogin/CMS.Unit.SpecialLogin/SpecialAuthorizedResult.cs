namespace CMS.Unit.SpecialLogin;

public class SpecialAuthorizedResult
{
	public static readonly SpecialAuthorizedResult Fail = new SpecialAuthorizedResult(null, SpecialAuthorizedResultType.CheckFail);

	public static readonly SpecialAuthorizedResult ParamterFail = new SpecialAuthorizedResult(null, SpecialAuthorizedResultType.ParamterFail);

	public SpecialAuthorizedResultType Type { get; }

	public string? UserId { get; }

	public SpecialAuthorizedResult(string? userId, SpecialAuthorizedResultType type)
	{
		Type = type;
		UserId = userId;
	}
}
