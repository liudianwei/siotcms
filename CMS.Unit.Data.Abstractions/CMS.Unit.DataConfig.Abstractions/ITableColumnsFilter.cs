using System;
using System.Collections.Generic;
using CMS.Unit.DataConfig.Models;

namespace CMS.Unit.DataConfig.Abstractions;

public interface ITableColumnsFilter
{
	List<FilingTableField> FilteredFillingTable(Guid filingTableId, List<FilingTableField> filingTableFields);

	List<AggregateTableField> FilteredAggregateTable(Guid filingTableId, List<AggregateTableField> filingTableFields);
}
