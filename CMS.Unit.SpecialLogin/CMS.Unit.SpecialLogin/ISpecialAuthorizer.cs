using System.Threading;
using System.Threading.Tasks;

namespace CMS.Unit.SpecialLogin;

public interface ISpecialAuthorizer
{
	Task<SpecialAuthorizedResult> AuthAsync(SpecialAuthorizeInput input, CancellationToken token = default(CancellationToken));
}
