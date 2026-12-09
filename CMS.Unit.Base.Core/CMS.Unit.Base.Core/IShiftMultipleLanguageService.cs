using System.Threading.Tasks;

namespace CMS.Unit.Base.Core;

public interface IShiftMultipleLanguageService
{
	Task SyncOriginalsAsync();

	Task InitializeAsync();
}
