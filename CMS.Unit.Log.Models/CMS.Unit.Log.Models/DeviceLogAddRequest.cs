using MediatR;

namespace CMS.Unit.Log.Models;

public class DeviceLogAddRequest : IRequest, IRequest<MediatR.Unit>, IBaseRequest
{
	public DeviceLogAddDTO DTO { get; init; }

	public DeviceLogAddRequest(DeviceLogAddDTO dto)
	{
		DTO = dto;
	}
}
