using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.Variable;
using CMS.Framework.Variable.Protocol;
using CMS.Framework.Variable.VariableConfig;

namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 批量修改变量
/// </summary>
public class IOVarBatchUpdateDto : VarBatchUpdateDto<IOVariableConfig>
{
	private ProtocalAddressConfig _protocalAddressConfig;

	private List<string> Addresses { get; set; }

	public string ProtocalName { get; set; }

	public string Model { get; set; }

	/// <summary>
	///
	/// </summary>
	public int? ReplacedInterval { get; set; }

	/// <summary>
	///
	/// </summary>
	public bool EnableReplacedInterval { get; set; }

	/// <summary>
	///
	/// </summary>
	public double? ReplacedZoom { get; set; }

	/// <summary>
	///
	/// </summary>
	public bool EnableReplacedZoom { get; set; }

	/// <summary>
	///
	/// </summary>
	public int? ReplacedDigit { get; set; }

	/// <summary>
	///
	/// </summary>
	public bool EnableReplacedDigit { get; set; }

	/// <summary>
	///
	/// </summary>
	public string? Address { get; set; }

	/// <summary>
	/// 地址处理方式
	/// </summary>
	public EAddressBatchUpdateRule EAddressBatchUpdateRule { get; set; }

	/// <summary>
	///
	/// </summary>
	public int? StrLength { get; set; }

	/// <summary>
	///
	/// </summary>
	public ReadWriteRule? ReplacedReadWriteRule { get; set; }

	/// <summary>
	///
	/// </summary>
	public ReadWriteMode? ReplacedReadWriteMode { get; set; }

	/// <summary>
	///
	/// </summary>
	public CollectMode? ReplacedCollectMode { get; set; }

	/// <summary>
	/// 数据类型
	/// </summary>
	public int Type { get; set; }

	/// <summary>
	///
	/// </summary>
	/// <param name="protocolCache"></param>
	public IOVarBatchUpdateDto SetContext(ProtocolCache protocolCache)
	{
		ProtocolInfo protocolInfo = protocolCache.Protocols.FirstOrDefault((ProtocolInfo e) => e.Name == ProtocalName);
		if (protocolInfo == null)
		{
			throw new ArgumentNullException(ProtocalName);
		}
		_protocalAddressConfig = protocolInfo.GetProtocalAddressConfig();
		return this;
	}

	/// <summary>
	///
	/// </summary>
	/// <param name="dto"></param>
	/// <param name="config"></param>
	protected override void UpdateConfig(VarTagUpdateWithHistoricDTO dto, IOVariableConfig config)
	{
		if (ReplacedReadWriteRule.HasValue)
		{
			config.ReadWriteRule = ReplacedReadWriteRule.Value;
		}
		if (ReplacedReadWriteMode.HasValue)
		{
			config.ReadWriteMode = ReplacedReadWriteMode.Value;
		}
		if (EnableReplacedInterval)
		{
			config.Interval = ReplacedInterval ?? 100;
		}
		if (ReplacedCollectMode.HasValue)
		{
			config.CollectMode = ReplacedCollectMode.Value;
		}
		if (EnableReplacedZoom)
		{
			config.Zoom = ReplacedZoom;
		}
		if (EnableReplacedDigit)
		{
			config.Digit = ReplacedDigit;
		}
		if (StrLength.HasValue)
		{
			config.StringLength = StrLength;
		}
		if (VariableDataTypeConverter.FromTypeIndex(Type) != VariableDataType.None)
		{
			dto.Type = Type;
		}
		if (!string.IsNullOrEmpty(Address))
		{
			switch (EAddressBatchUpdateRule)
			{
			case EAddressBatchUpdateRule.Same:
				config.Address = Address;
				break;
			case EAddressBatchUpdateRule.Increment:
			case EAddressBatchUpdateRule.Decrement:
				config.Address = Addresses.First();
				Addresses.RemoveAt(0);
				break;
			}
		}
	}

	/// <summary>
	///
	/// </summary>
	protected override void ProcessBefore()
	{
		base.ProcessBefore();
		if (!string.IsNullOrEmpty(Address))
		{
			switch (EAddressBatchUpdateRule)
			{
			case EAddressBatchUpdateRule.Increment:
				Addresses = _protocalAddressConfig.GenerateAddresses(Model, VariableDataTypeConverter.ToTypeString(VariableDataTypeConverter.FromTypeIndex(Type)), Address, StrLength?.ToString(), ClientVariables.Count - 1).ToList();
				break;
			case EAddressBatchUpdateRule.Decrement:
				Addresses = _protocalAddressConfig.GenerateAddresses(Model, VariableDataTypeConverter.ToTypeString(VariableDataTypeConverter.FromTypeIndex(Type)), Address, StrLength?.ToString(), ClientVariables.Count - 1, reverse: true).ToList();
				break;
			}
			if (Addresses != null)
			{
				Addresses = new List<string> { Address }.Concat(Addresses).ToList();
			}
		}
	}
}
