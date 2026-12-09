using System;
using System.Collections.Generic;
using CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;
using MediatR;

namespace CMS.Unit.Debugs.Abstractions;

/// <summary>
/// 数据调试添加请求.
/// </summary>
public class DataDebugAddListRequest : IRequest, IRequest<MediatR.Unit>, IBaseRequest
{
	public static bool Enabled
	{
		get
		{
			string environmentVariable = Environment.GetEnvironmentVariable("ServerDebugEnabled");
			bool result;
			if (environmentVariable != null)
			{
				return bool.TryParse(environmentVariable, out result) & result;
			}
			return true;
		}
	}

	public List<DataDebugCreateDto> DTOs { get; set; } = new List<DataDebugCreateDto>();

	/// <summary>
	///
	/// </summary>
	/// <param name="dtos"></param>
	public DataDebugAddListRequest(List<DataDebugCreateDto> dtos)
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
	public DataDebugAddListRequest(DataDebugCreateDto dto)
	{
		if (Enabled)
		{
			DTOs.Add(dto);
		}
	}
}
