using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Unit.Debugs.DataSourceImpl;

/// <summary>
/// 数据调试数据处理单元配置
/// </summary>
public class DataDebugDataProcessingUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type { get; } = "DataDebug";

	public Type HandlerType { get; } = typeof(DataDebugDataProcessingUnit);

	public string GroupName { get; set; }

	/// <summary>
	/// 标识，数据表Id.
	/// </summary>
	public Guid TableId { get; set; }

	/// <summary>
	/// 标识，数据表名.
	/// </summary>
	public string TableName { get; set; }

	/// <summary>
	/// 监听的topic，建议为处理器的第一个单元Id.
	/// </summary>
	public string Topic { get; set; }

	/// <summary>
	///
	/// </summary>
	/// <param name="id"></param>
	/// <param name="tableId"></param>
	/// <param name="name"></param>
	/// <param name="topic"></param>
	public DataDebugDataProcessingUnitConfig(string id, Guid tableId, string name, string topic)
	{
		ID = id;
		TableId = tableId;
		TableName = name;
		Topic = topic;
	}

	public void Check()
	{
	}
}
