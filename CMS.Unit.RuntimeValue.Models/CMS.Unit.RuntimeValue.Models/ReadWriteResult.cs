using System.Collections.Generic;
using CMS.Framework.Variable;

namespace CMS.Unit.RuntimeValue.Models;

public class ReadWriteResult<TType> : WithCodeContentResult<ReadWriteCodeResult, TType>
{
	public Dictionary<string, VarValueCheckResult>? CheckResults { get; set; }

	public string? TraceId { get; set; }
}
