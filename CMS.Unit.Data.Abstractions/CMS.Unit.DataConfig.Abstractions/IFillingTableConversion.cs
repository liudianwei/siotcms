using System.Threading.Tasks;

namespace CMS.Unit.DataConfig.Abstractions;

public interface IFillingTableConversion
{
	Task<MigratorTypeInfo> GetMigratorTypeAsync(string name);
}
