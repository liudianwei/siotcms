using MediatR;

namespace CMS.Unit.Log.Models;

public class DeviceLogAddListRequest : IRequest, IRequest<MediatR.Unit>, IBaseRequest
{
	public DeviceLogAddDTO[] DTO { get; init; }

	public DeviceLogAddListRequest(DeviceLogAddDTO[] dto)
	{
		DTO = dto;
	}
}
