namespace CMS.Framework.Expression.Abstractions;

public interface IExpressionFunctionProvider
{
	string Name { get; }

	object GetFunctionContext();

	string? PrepareFunction(string function, string functionSegment);

	string[] DetectFunctionParameter(string funtion, string functionSegment);
}
