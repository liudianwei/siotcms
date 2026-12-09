using System.Collections.Generic;
using Ao.Stock.Mirror;

namespace CMS.Unit.Spc.Models.Dtos;

public class ExecutionContextDto
{
	public IList<double> QC { get; set; }

	public IReadOnlyList<IQueryTranslateResult> QueryTranslateResults { get; set; }

	public ExecutionContextDto Copy(ExecutionContextDto source)
	{
		QC = source?.QC;
		QueryTranslateResults = source?.QueryTranslateResults;
		return this;
	}
}
