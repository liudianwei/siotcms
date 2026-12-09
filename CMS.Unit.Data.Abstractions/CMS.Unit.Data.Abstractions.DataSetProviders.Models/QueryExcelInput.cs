using System.Collections.Generic;
using NPOI.SS.UserModel;

namespace CMS.Unit.Data.Abstractions.DataSetProviders.Models;

public class QueryExcelInput
{
	public IWorkbook? Workbook { get; set; }

	public Dictionary<string, int>? StartRowMap { get; set; }
}
