using MediatR;

namespace CMS.Unit.Log.Models;

public class LoginLogAddRequest : IRequest, IRequest<MediatR.Unit>, IBaseRequest, INotification
{
	public LoginLogAddDTO DTO { get; init; }

	public LoginLogAddRequest(LoginLogAddDTO dto)
	{
		DTO = dto;
	}
}
