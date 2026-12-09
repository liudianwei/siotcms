using System.Collections.Generic;
using System.IO;
using System.Text;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;

namespace CMS.Unit.Data.Abstractions.DataSetProviders.Models;

public class CsvQueryExcelResult : QueryExcelResultBase
{
	public MemoryStream TargetStream { get; }

	public StreamWriter Writer { get; }

	public CsvQueryExcelResult(IList<GetDataResultBack?> backs)
		: base(backs)
	{
		TargetStream = new MemoryStream();
		Writer = new StreamWriter(TargetStream, Encoding.UTF8);
	}

	public override bool ToExcel(Stream stream)
	{
		Writer.Flush();
		TargetStream.Flush();
		TargetStream.Position = 0L;
		TargetStream.CopyTo(stream);
		return true;
	}

	protected override void OnDisposed()
	{
		TargetStream.Dispose();
	}
}
