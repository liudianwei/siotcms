using System.Security.Claims;
using System.Threading.Tasks;

namespace CMS.Framework.AspNetCore;

public interface IAuthenticateService
{
	ValueTask<string> IssueToken(string id);

	ValueTask<string> IssueToken(string id, Claim[] claims, bool foreNoExpires = false);
}
