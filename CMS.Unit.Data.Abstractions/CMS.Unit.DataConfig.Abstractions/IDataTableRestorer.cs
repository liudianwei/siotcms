using System.Threading.Tasks;

namespace CMS.Unit.DataConfig.Abstractions;

public interface IDataTableRestorer
{
	Task RestoreAsync();
}
