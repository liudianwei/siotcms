using System;
using System.Collections.Generic;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.Connection.Services.Apis;

public class TableStructure
{
	public class TableColumn
	{
		public string ColumnName { get; set; }

		public FieldType FieldType { get; set; } = FieldType.文本;
	}

	public Guid TableID { get; set; }

	public string TableName { get; set; }

	public Guid FolderID { get; set; }

	public List<TableColumn> TableColumns { get; set; }
}
