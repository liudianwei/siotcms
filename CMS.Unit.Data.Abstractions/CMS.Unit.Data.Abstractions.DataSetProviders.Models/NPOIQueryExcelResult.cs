using System.Collections.Generic;
using System.IO;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using NPOI.SS.UserModel;

namespace CMS.Unit.Data.Abstractions.DataSetProviders.Models;

public class NPOIQueryExcelResult : QueryExcelResultBase
{
	public IWorkbook WorkBook { get; }

	public NPOIQueryExcelResult(IList<GetDataResultBack?> backs, IWorkbook workBook)
		: base(backs)
	{
		WorkBook = workBook;
	}

	public override bool ToExcel(Stream stream)
	{
		WorkBook.Write(stream, leaveOpen: true);
		return true;
	}

	protected override void OnDisposed()
	{
		WorkBook.Dispose();
	}
}
