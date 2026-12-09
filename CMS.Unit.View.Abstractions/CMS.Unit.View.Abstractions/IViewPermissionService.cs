using System.Threading.Tasks;
using CMS.Unit.View.Models;

namespace CMS.Unit.View.Abstractions;

public interface IViewPermissionService
{
	Task<AuthPermissionCollection[]> GetAuthPermissionAsync();

	Task<string[]> GetUsingModulesAsync();
}
