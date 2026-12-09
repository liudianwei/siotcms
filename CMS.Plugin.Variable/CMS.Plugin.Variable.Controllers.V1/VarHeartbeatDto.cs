using System;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Controllers.V1;

/// <summary>
/// 心跳配置
/// </summary>
public class VarHeartbeatDto
{
	/// <summary>
	/// 新增时为0或不传
	/// </summary>
	public int Id { get; set; }

	/// <summary>
	/// 心跳名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 心跳间隔
	/// </summary>
	public int Interval { get; set; }

	/// <summary>
	/// 是否启用
	/// </summary>
	public bool Enabled { get; set; }

	/// <summary>
	/// 心跳配置，type 0 表达式，type 1 变化值
	/// </summary>
	public VarHeartbeatConfig[] Config { get; set; } = Array.Empty<VarHeartbeatConfig>();

	/// <summary>
	/// 检查Dto
	/// </summary>
	/// <returns></returns>
	/// <exception cref="T:System.ArgumentOutOfRangeException"></exception>
	public (bool Result, string? Message) Check()
	{
		if (string.IsNullOrWhiteSpace(Name))
		{
			return (Result: false, Message: "心跳名称不能为空");
		}
		if (Interval <= 0)
		{
			return (Result: false, Message: "心跳间隔需要大于0");
		}
		VarHeartbeatConfig[] config = Config;
		foreach (VarHeartbeatConfig varHeartbeatConfig in config)
		{
			switch (varHeartbeatConfig.Type)
			{
			case VarHeartbeatType.Expression:
				if (string.IsNullOrWhiteSpace(varHeartbeatConfig.Value))
				{
					return (Result: false, Message: "表达式不能为空");
				}
				break;
			case VarHeartbeatType.RangeValue:
			{
				if (string.IsNullOrWhiteSpace(varHeartbeatConfig.Value))
				{
					return (Result: false, Message: "变化值不能为空");
				}
				string[] array = varHeartbeatConfig.Value.Split('~');
				if (array.Length != 2)
				{
					return (Result: false, Message: "变化值格式错误");
				}
				if (!int.TryParse(array[0], out var _) || !int.TryParse(array[1], out var _))
				{
					return (Result: false, Message: "变化值非数值");
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		return (Result: true, Message: null);
	}

	/// <summary>
	/// 生成实体
	/// </summary>
	/// <returns></returns>
	public VarHeartbeat GetEntity()
	{
		return new VarHeartbeat
		{
			Id = Id,
			Name = Name,
			Interval = Interval,
			Enabled = Enabled,
			Config = Config
		};
	}
}
