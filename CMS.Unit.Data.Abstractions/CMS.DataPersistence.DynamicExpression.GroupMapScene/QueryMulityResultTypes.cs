using System;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

[Flags]
public enum QueryMulityResultTypes
{
	Succeed = 0,
	NoMainDataSet = 1,
	NoDataSet = 2,
	FieldNotFound = NoMainDataSet | NoDataSet
}
