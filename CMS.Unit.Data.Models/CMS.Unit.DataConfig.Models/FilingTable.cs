using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig.Models;

public class FilingTable
{
	public Guid Id { get; set; }

	public Guid FolderId { get; set; }

	public string Name { get; set; }

	public int Sort { get; set; }

	public bool Enable { get; set; }

	public DateTime CreateDateTime { get; set; }

	public SelectMode OperationMode { get; set; }

	public ICollection<OperationType>? OperationTypes { get; set; }

	public SelectMode FunctionMode { get; set; }

	public ICollection<FilingTableFunctionType>? FunctionTypes { get; set; }

	public ICollection<string>? ExtendedHeaders { get; set; } = new string[1] { "记录时间" };

	[Required]
	[DefaultValue(FilingTableTypes.Normal)]
	public FilingTableTypes TableType { get; set; }

	public string? UniqueColumnId { get; set; }

	public bool CacheConfig_EnableCache { get; set; }

	public int CacheConfig_QuantityLimit { get; set; }

	public int CacheConfig_TimeSpanLimit { get; set; }

	public TimeUnit CacheConfig_TimeSpanLimitUnit { get; set; }

	public string CacheConfig_ClearCache { get; set; } = string.Empty;

	public bool StorageConfig_EnableClear { get; set; }

	public int StorageConfig_RetentionValue { get; set; }

	public TimeUnit StorageConfig_RetentionUnit { get; set; }

	public bool StorageConfig_BackupBeforeClear { get; set; }

	public string StorageConfig_BackupPath { get; set; } = string.Empty;

	public DateTime GetRetainDateTime(DateTime dateTime)
	{
		if (StorageConfig_RetentionValue <= 0)
		{
			return dateTime;
		}
		return StorageConfig_RetentionUnit switch
		{
			TimeUnit.秒 => dateTime.AddSeconds(-StorageConfig_RetentionValue), 
			TimeUnit.分 => dateTime.AddMinutes(-StorageConfig_RetentionValue), 
			TimeUnit.时 => dateTime.AddHours(-StorageConfig_RetentionValue), 
			TimeUnit.日 => dateTime.AddDays(-StorageConfig_RetentionValue), 
			TimeUnit.月 => dateTime.AddMonths(-StorageConfig_RetentionValue), 
			TimeUnit.年 => dateTime.AddYears(-StorageConfig_RetentionValue), 
			_ => dateTime, 
		};
	}
}
