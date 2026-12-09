using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig;

public static class FolderExtensions
{
	private static readonly IEnumerable<FolderOperationType> AllOperationType = Enum.GetValues<FolderOperationType>();

	public static Folder FillInTypes(this Folder folder)
	{
		folder.OperationTypes = folder.Operations().ToArray();
		return folder;
	}

	public static IEnumerable<Folder> FillInTypes(this IEnumerable<Folder> folders)
	{
		foreach (Folder folder in folders)
		{
			folder.FillInTypes();
		}
		return folders;
	}

	public static IEnumerable<FolderOperationType> Operations(this Folder folder)
	{
		switch (folder.OperationMode)
		{
		case SelectMode.All:
			return AllOperationType;
		case SelectMode.Include:
		{
			IEnumerable<FolderOperationType> allOperationType2 = AllOperationType;
			IEnumerable<FolderOperationType> operationTypes = folder.OperationTypes;
			return allOperationType2.Intersect(operationTypes ?? Enumerable.Empty<FolderOperationType>()).Distinct();
		}
		case SelectMode.Exclude:
		{
			IEnumerable<FolderOperationType> allOperationType = AllOperationType;
			IEnumerable<FolderOperationType> operationTypes = folder.OperationTypes;
			return allOperationType.Except(operationTypes ?? Enumerable.Empty<FolderOperationType>()).Distinct();
		}
		default:
			return Enumerable.Empty<FolderOperationType>();
		}
	}
}
