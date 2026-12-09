namespace FastBIRe;

public record SourceTableColumnDefine : TableColumnDefine
{
	public bool IsGroup { get; set; }

	public TableColumnDefine DestColumn { get; set; }

	public ToRawMethod Method { get; set; }

	public SourceTableColumnDefine(string? field, string raw, bool isGroup, TableColumnDefine destColumn, ToRawMethod method, string rawFormat, bool onlySet = false)
		: base(field, raw, rawFormat, onlySet)
	{
		Field = field;
		Raw = raw;
		IsGroup = isGroup;
		DestColumn = destColumn;
		Method = method;
		RawFormat = rawFormat;
		OnlySet = onlySet;
	}

	public SourceTableColumnDefine Copy()
	{
		return new SourceTableColumnDefine(this);
	}

	public SourceTableColumnDefine SetIndex(string group, int order = 0, bool desc = false)
	{
		SetIndex(group, order, desc, false);
		return this;
	}

	public SourceTableColumnDefine SetExpandDateTime(bool expand = true, bool destExpand = false)
	{
		base.SetExpandDateTime(expand);
		if (destExpand && DestColumn != null)
		{
			DestColumn.SetExpandDateTime(destExpand);
		}
		return this;
	}

	public new SourceTableColumnDefine SetExpandDateTime(bool expand = true)
	{
		base.SetExpandDateTime(expand);
		return this;
	}

	public SourceTableColumnDefine AllNotNull()
	{
		Nullable = false;
		if (DestColumn != null)
		{
			DestColumn.Nullable = false;
		}
		return this;
	}
}
