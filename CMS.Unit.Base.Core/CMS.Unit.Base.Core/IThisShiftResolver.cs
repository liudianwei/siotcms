using System.Threading.Tasks;

namespace CMS.Unit.Base.Core;

public interface IThisShiftResolver
{
	Task<TimeSpans?> GetThisShiftAsync();

	Task<TimeSpans?> GetThisShiftDateAsync();
}
