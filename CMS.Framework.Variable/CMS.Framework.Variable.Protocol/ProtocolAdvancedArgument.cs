using System;
using System.Text.Json.Serialization;

namespace CMS.Framework.Variable.Protocol;

public class ProtocolAdvancedArgument
{
	[JsonPropertyName("moduleName")]
	public string ModuleName { get; set; } = string.Empty;

	[JsonPropertyName("moduleParams")]
	public ProtocolArgument[] ModuleArguments { get; set; } = Array.Empty<ProtocolArgument>();
}
