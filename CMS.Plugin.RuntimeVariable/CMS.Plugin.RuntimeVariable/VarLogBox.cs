using System;
using System.Collections.Generic;
using CMS.Framework.Variable;
using CMS.RuntimeDb.Models.Enums;
using CMS.Unit.Log.Models;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.RuntimeVariable;

public class VarLogBox : IVarLogBox
{
	public VarTag Tag;

	public VarGroup? Group;

	public VarTunnel? Tunnel;

	public VarLogBox(VarTag tag, VarGroup? group, VarTunnel? tunnel)
	{
		Tag = tag;
		Group = group;
		Tunnel = tunnel;
	}

	public DeviceLogAddDTO CreateLog(string userName, string? writeValue, string? preValue, in DateTime time, string? page = null, string? component = null, string? @event = null)
	{
		return new DeviceLogAddDTO
		{
			DynamicParams = new Dictionary<string, string>(2)
			{
				{
					"value",
					writeValue ?? string.Empty
				},
				{
					"preValue",
					preValue ?? string.Empty
				}
			},
			Type = LogType.WriteTag,
			RecordTime = time,
			TagName = Tag.Name,
			TagDataType = ((Tag.DataType == VariableDataType.Object) ? Tag.DataTypeRefId : VariableDataTypeConverter.ToTypeIndex(Tag.DataType)),
			PreTagValue = preValue,
			CurrentTagValue = writeValue,
			UserName = userName,
			TagDescription = (Tag.Description ?? string.Empty),
			Source = VariableTypeConverter.ToSourceString(Tunnel?.Type),
			Device = (Tunnel?.Name ?? string.Empty),
			Group = (Group?.Name ?? string.Empty),
			Page = (page ?? string.Empty),
			Component = (component ?? string.Empty),
			Event = (@event ?? string.Empty)
		};
	}

	DeviceLogAddDTO IVarLogBox.CreateLog(string userName, string? writeValue, string? preValue, in DateTime time, string? page = null, string? component = null, string? @event = null)
	{
		return CreateLog(userName, writeValue, preValue, in time, page, component, @event);
	}
}
