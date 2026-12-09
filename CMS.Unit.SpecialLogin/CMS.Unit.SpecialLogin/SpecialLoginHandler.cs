using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.AspNetCore;
using CMS.RuntimeDb.Models.Enums;
using CMS.Unit.Log.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.SpecialLogin;

public class SpecialLoginHandler : INotificationHandler<LoginLogAddRequest>
{
	private readonly IServiceScopeFactory serviceScopeFactory;

	public SpecialLoginHandler(IServiceScopeFactory serviceScopeFactory)
	{
		this.serviceScopeFactory = serviceScopeFactory;
	}

	public async Task Handle(LoginLogAddRequest request, CancellationToken cancellationToken)
	{
		if (request.DTO.Type != LogType.Logout)
		{
			return;
		}
		LoginLogAddDTO dTO = request.DTO;
		if (!(dTO is WithTokenLoginLogAddDTO dTO2))
		{
			return;
		}
		using IServiceScope scope = serviceScopeFactory.CreateScope();
		await scope.ServiceProvider.GetRequiredService<UserTokenService>().KeyDeleteAsync(dTO2.UserName, dTO2.Token);
		if (!string.IsNullOrEmpty(dTO2.ClientId))
		{
			SpecialLoginManager.LoginedMap.Remove(dTO2.ClientId, out SpecialLoginManager.LoginInfo _);
		}
	}
}
