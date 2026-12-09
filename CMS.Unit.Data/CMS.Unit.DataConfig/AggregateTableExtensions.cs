using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig;

public static class AggregateTableExtensions
{
	private static readonly IEnumerable<OperationType> AllOperationType = Enum.GetValues<OperationType>();

	private static readonly IEnumerable<AggregateTableFunctionType> AllFunctionType = Enum.GetValues<AggregateTableFunctionType>();

	public static AggregateTable FillInTypes(this AggregateTable aggregateTable)
	{
		aggregateTable.OperationTypes = aggregateTable.Operations().ToArray();
		aggregateTable.FunctionTypes = aggregateTable.Functions().ToArray();
		return aggregateTable;
	}

	public static IEnumerable<AggregateTable> FillInTypes(this IEnumerable<AggregateTable> aggregateTables)
	{
		foreach (AggregateTable aggregateTable in aggregateTables)
		{
			aggregateTable.FillInTypes();
		}
		return aggregateTables;
	}

	public static IEnumerable<OperationType> Operations(this AggregateTable aggregateTable)
	{
		switch (aggregateTable.OperationMode)
		{
		case SelectMode.All:
			return AllOperationType;
		case SelectMode.Include:
		{
			IEnumerable<OperationType> allOperationType2 = AllOperationType;
			IEnumerable<OperationType> operationTypes = aggregateTable.OperationTypes;
			return allOperationType2.Intersect(operationTypes ?? Enumerable.Empty<OperationType>()).Distinct();
		}
		case SelectMode.Exclude:
		{
			IEnumerable<OperationType> allOperationType = AllOperationType;
			IEnumerable<OperationType> operationTypes = aggregateTable.OperationTypes;
			return allOperationType.Except(operationTypes ?? Enumerable.Empty<OperationType>()).Distinct();
		}
		default:
			return Enumerable.Empty<OperationType>();
		}
	}

	public static IEnumerable<AggregateTableFunctionType> Functions(this AggregateTable aggregateTable)
	{
		switch (aggregateTable.FunctionMode)
		{
		case SelectMode.All:
			return AllFunctionType;
		case SelectMode.Include:
		{
			IEnumerable<AggregateTableFunctionType> allFunctionType2 = AllFunctionType;
			IEnumerable<AggregateTableFunctionType> functionTypes = aggregateTable.FunctionTypes;
			return allFunctionType2.Intersect(functionTypes ?? Enumerable.Empty<AggregateTableFunctionType>()).Distinct();
		}
		case SelectMode.Exclude:
		{
			IEnumerable<AggregateTableFunctionType> allFunctionType = AllFunctionType;
			IEnumerable<AggregateTableFunctionType> functionTypes = aggregateTable.FunctionTypes;
			return allFunctionType.Except(functionTypes ?? Enumerable.Empty<AggregateTableFunctionType>()).Distinct();
		}
		default:
			return Enumerable.Empty<AggregateTableFunctionType>();
		}
	}
}
