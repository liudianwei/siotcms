namespace CMS.Framework.Variable;

public readonly struct VarValueCheckResult(bool succeed, object? value, object? max, object? min)
{
	public readonly bool Succeed = succeed;

	public readonly object? Max = max;

	public readonly object? Min = min;

	public readonly object? Value = value;

	public override string ToString()
	{
		return $"{{Succeed:{Succeed}, Value:{Value}, Range:{Min} - {Max}}}";
	}
}
