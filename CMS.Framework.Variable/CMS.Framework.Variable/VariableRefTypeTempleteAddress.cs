using System.Collections.Generic;
using System.Linq;
using CMS.Framework.Expression;

namespace CMS.Framework.Variable;

public class VariableRefTypeTempleteAddress : VariableRefTypeTemplate
{
	public string? Address { get; set; }

	public new VariableRefTypeTempleteAddress[]? Children { get; set; }

	public static VariableRefTypeTempleteAddress ConvertToWithAddress(VariableRefTypeTemplate original, Dictionary<string, object> @params)
	{
		string address = string.Empty;
		if (!string.IsNullOrEmpty(original.AddressRule))
		{
			address = new ExpressionTemplateProcessor().ProcessTemplate(original.AddressRule, @params);
		}
		return new VariableRefTypeTempleteAddress
		{
			Type = original.Type,
			Name = original.Name,
			Description = original.Description,
			Extends = original.Extends,
			Lengths = original.Lengths,
			Element = original.Element,
			Children = original.Children?.Select((VariableRefTypeTemplate x) => ConvertToWithAddress(x, @params)).ToArray(),
			Address = address,
			AddressRule = original.AddressRule
		};
	}
}
