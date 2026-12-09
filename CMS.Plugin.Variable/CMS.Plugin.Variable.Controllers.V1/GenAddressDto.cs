using CMS.Framework.Variable;

namespace CMS.Plugin.Variable.Controllers.V1;

public class GenAddressDto
{
	public int Type { get; set; }

	public VariableRefTypeContent? TypeContent { get; set; }

	public string Params { get; set; }
}
