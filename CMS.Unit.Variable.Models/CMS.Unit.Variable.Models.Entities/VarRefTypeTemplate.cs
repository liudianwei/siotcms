using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;
using CMS.Framework.Variable;

namespace CMS.Unit.Variable.Models.Entities;

public class VarRefTypeTemplate : TimeEntityBase
{
	[Key]
	public string Key { get; set; }

	public Dictionary<string, VariableInfo>? Template { get; set; }
}
