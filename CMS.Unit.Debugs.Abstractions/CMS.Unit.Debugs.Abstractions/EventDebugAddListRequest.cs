using System;
using System.Collections.Generic;
using CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;
using MediatR;

namespace CMS.Unit.Debugs.Abstractions;

/// <summary>
/// 事件调试添加请求.
/// </summary>
public class EventDebugAddListRequest : IRequest, IRequest<MediatR.Unit>, IBaseRequest
{
	public static bool Enabled
	{
		get
		{
			string environmentVariable = Environment.GetEnvironmentVariable("EventDebugEnabled");
			bool result;
			if (environmentVariable != null)
			{
				return bool.TryParse(environmentVariable, out result) & result;
			}
			return true;
		}
	}

	public List<EventDebugCreateDto> DTOs { get; set; } = new List<EventDebugCreateDto>();

	/// <summary>
	///
	/// </summary>
	/// <param name="dtos"></param>
	public EventDebugAddListRequest(List<EventDebugCreateDto> dtos)
	{
		if (Enabled)
		{
			DTOs = dtos;
		}
	}

	/// <summary>
	///
	/// </summary>
	/// <param name="dto"></param>
	public EventDebugAddListRequest(EventDebugCreateDto dto)
	{
		if (Enabled)
		{
			DTOs.Add(dto);
		}
	}
}
