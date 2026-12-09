using System.Collections.Generic;

namespace CMS.Unit.SpecialLogin;

public class SpecialAuthorizeInput
{
	public string Input { get; }

	public IDictionary<string, object>? Properties { get; }

	public SpecialAuthorizeInput(string input)
	{
		Input = input;
		Properties = new Dictionary<string, object>();
	}
}
