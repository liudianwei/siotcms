using System.Threading.Tasks;

namespace CMS.Framework.Login;

public interface ILoginRule<TUser> where TUser : class
{
	int Order { get; set; }

	Task<bool> IsAcceptAsync(CheckPasswordContext<TUser> context);

	Task<bool> CheckPasswordAsync(CheckPasswordContext<TUser> context);
}
