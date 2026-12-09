using MediatR;

namespace CMS.Unit.Log.Models;

public class ModuleLogAddRequest : IRequest, IRequest<MediatR.Unit>, IBaseRequest
{
	public ModuleLogAddDTO DTO { get; init; }

	public ModuleLogAddRequest(ModuleLogAddDTO dto)
	{
		DTO = dto;
	}
}
