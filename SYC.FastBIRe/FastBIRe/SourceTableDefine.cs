using System.Collections.Generic;
using System.Linq;

namespace FastBIRe;

public record SourceTableDefine(string Table, IReadOnlyList<SourceTableColumnDefine> Columns)
{
	public List<TableColumnDefine> DestColumn => Columns.Select((SourceTableColumnDefine x) => x.DestColumn).ToList();
}
