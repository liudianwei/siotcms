using System.Collections.Generic;
using System.Linq;
using DatabaseSchemaReader.Compare;

namespace FastBIRe;

public class CompareWithModifyResult
{
	public CompareSchemas? Schemas { get; set; }

	public CompareWithModifyResultTypes Type { get; set; }

	public List<string> Execute()
	{
		if (Schemas == null)
		{
			return new List<string>(0);
		}
		return (from x in Schemas.ExecuteResult()
			select x.Script).ToList();
	}
}
