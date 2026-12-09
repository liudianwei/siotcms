using System.Threading.Tasks;
using CMS.Unit.View.Models;
using CMS.Unit.View.Models.Entities;

namespace CMS.Unit.View.Abstractions;

public interface IViewInfoService
{
	string GetViewDefaultContent();

	Task<ViewFullInfo> FindViewAsync(long id);

	Task<long> UpdateViewAsync(ViewInfo viewInfo);
}
