using System.Collections.Generic;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class DataOperationConfig
{
	public Sheet Sheet { get; set; }

	public int Operation { get; set; }

	public int Count { get; set; }

	public bool CountChecked { get; set; }

	public List<Field> FieldList { get; set; }

	public List<FilterField> FilterList { get; set; }

	public List<SortField> SortList { get; set; }
}
