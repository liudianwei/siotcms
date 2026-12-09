using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace CMS.DBDynamicAccess.Abstractions.Models;

public class DBSetsAddModel
{
	public string BusinessIdentification { get; set; } = string.Empty;

	public string EntityClassName { get; set; } = string.Empty;

	public string PrimaryKey { get; set; } = string.Empty;

	public Dictionary<string, Type> EntityProperties { get; set; } = new Dictionary<string, Type>();

	public Dictionary<string, CustomAttributeBuilder> AttributeBuilders { get; set; } = new Dictionary<string, CustomAttributeBuilder>();
}
