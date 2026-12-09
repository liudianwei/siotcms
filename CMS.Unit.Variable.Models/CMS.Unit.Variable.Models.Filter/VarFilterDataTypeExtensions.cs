using System;
using CMS.Framework.Variable;

namespace CMS.Unit.Variable.Models.Filter;

public static class VarFilterDataTypeExtensions
{
	public static VariableDataType ToVariableDataType(this VarFilterDataType type)
	{
		return type switch
		{
			VarFilterDataType.Bool => VariableDataType.Bool, 
			VarFilterDataType.Number => VariableDataType.IntegerTypes, 
			VarFilterDataType.Single => VariableDataType.FloatTypes, 
			VarFilterDataType.String => VariableDataType.StringTypes, 
			VarFilterDataType.DateTime => VariableDataType.DateTimeTypes, 
			VarFilterDataType.Reference => VariableDataType.ReferenceTypes, 
			_ => throw new NotImplementedException(), 
		};
	}
}
