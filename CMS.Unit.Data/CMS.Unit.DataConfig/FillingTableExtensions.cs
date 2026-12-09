using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig;

public static class FillingTableExtensions
{
	private static readonly IEnumerable<OperationType> AllOperationType = Enum.GetValues<OperationType>();

	private static readonly IEnumerable<FilingTableFunctionType> AllFunctionType = Enum.GetValues<FilingTableFunctionType>();

	public static FilingTable FillInTypes(this FilingTable filingTable)
	{
		filingTable.OperationTypes = filingTable.Operations().ToArray();
		filingTable.FunctionTypes = filingTable.Functions().ToArray();
		return filingTable;
	}

	public static IEnumerable<FilingTable> FillInTypes(this IEnumerable<FilingTable> filingTables)
	{
		foreach (FilingTable filingTable in filingTables)
		{
			filingTable.FillInTypes();
		}
		return filingTables;
	}

	public static IEnumerable<OperationType> Operations(this FilingTable filingTable)
	{
		switch (filingTable.OperationMode)
		{
		case SelectMode.All:
			return AllOperationType;
		case SelectMode.Include:
		{
			IEnumerable<OperationType> allOperationType2 = AllOperationType;
			IEnumerable<OperationType> operationTypes = filingTable.OperationTypes;
			return allOperationType2.Intersect(operationTypes ?? Enumerable.Empty<OperationType>()).Distinct();
		}
		case SelectMode.Exclude:
		{
			IEnumerable<OperationType> allOperationType = AllOperationType;
			IEnumerable<OperationType> operationTypes = filingTable.OperationTypes;
			return allOperationType.Except(operationTypes ?? Enumerable.Empty<OperationType>()).Distinct();
		}
		default:
			return Enumerable.Empty<OperationType>();
		}
	}

	public static IEnumerable<FilingTableFunctionType> Functions(this FilingTable filingTable)
	{
		switch (filingTable.FunctionMode)
		{
		case SelectMode.All:
			return AllFunctionType;
		case SelectMode.Include:
		{
			IEnumerable<FilingTableFunctionType> allFunctionType2 = AllFunctionType;
			IEnumerable<FilingTableFunctionType> functionTypes = filingTable.FunctionTypes;
			return allFunctionType2.Intersect(functionTypes ?? Enumerable.Empty<FilingTableFunctionType>()).Distinct();
		}
		case SelectMode.Exclude:
		{
			IEnumerable<FilingTableFunctionType> allFunctionType = AllFunctionType;
			IEnumerable<FilingTableFunctionType> functionTypes = filingTable.FunctionTypes;
			return allFunctionType.Except(functionTypes ?? Enumerable.Empty<FilingTableFunctionType>()).Distinct();
		}
		default:
			return Enumerable.Empty<FilingTableFunctionType>();
		}
	}
}
