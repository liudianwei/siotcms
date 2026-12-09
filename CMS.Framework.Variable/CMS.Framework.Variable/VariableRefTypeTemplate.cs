using System.Collections.Generic;

namespace CMS.Framework.Variable;

public class VariableRefTypeTemplate : VariableRefTypeContent
{
	public string? AddressRule { get; set; }

	public new VariableRefTypeTemplate[]? Children { get; set; }

	public static VariableRefTypeTemplate ConvertToWithRule(VariableRefTypeContent original, VariableRefTypeTemplate? templete)
	{
		List<VariableRefTypeTemplate> list = new List<VariableRefTypeTemplate>();
		if (original.Children != null)
		{
			for (int i = 0; i < original.Children.Length; i++)
			{
				VariableRefTypeTemplate templete2 = null;
				if (templete != null && templete.Children != null && i < templete.Children.Length)
				{
					templete2 = templete.Children[i];
				}
				list.Add(ConvertToWithRule(original.Children[i], templete2));
			}
		}
		return new VariableRefTypeTemplate
		{
			Type = original.Type,
			Name = original.Name,
			Description = original.Description,
			Extends = original.Extends,
			Lengths = original.Lengths,
			Element = original.Element,
			Children = list.ToArray(),
			AddressRule = templete?.AddressRule
		};
	}
}
