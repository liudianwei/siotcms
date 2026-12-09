using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Unit.Alarm.Models;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;

namespace CMS.Unit.DataConfig;

public class AlarmTableColumnsFilter : ITableColumnsFilter
{
	public List<AggregateTableField> FilteredAggregateTable(Guid filingTableId, List<AggregateTableField> filingTableFields)
	{
		return filingTableFields;
	}

	public List<FilingTableField> FilteredFillingTable(Guid filingTableId, List<FilingTableField> filingTableFields)
	{
		if (filingTableId == AlarmTableConst.AlarmRealtimeTableID || filingTableId == AlarmTableConst.AlarmHistoryTableID)
		{
			filingTableFields = filingTableFields.Where((FilingTableField o) => !o.FieldName.Equals(AlarmTableConst.报警点ID)).ToList();
		}
		return filingTableFields;
	}
}
