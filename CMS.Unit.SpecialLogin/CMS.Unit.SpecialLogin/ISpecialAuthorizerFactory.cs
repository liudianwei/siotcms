using System;
using System.Threading.Tasks;

namespace CMS.Unit.SpecialLogin;

public interface ISpecialAuthorizerFactory
{
	string Type { get; }

	string GetName(IServiceProvider provider);

	Task<ISpecialAuthorizer> CreateAsync(IServiceProvider provider);
}
