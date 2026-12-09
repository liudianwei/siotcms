using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Models.ObjectExtending;

namespace CMS.Unit.Authority.Services.Abstractions;

public interface IUserExtendConfig
{
	List<CMSExtraPropertyConfig> GetExtraPropertyConfigs();

	Task<List<CMSExtraPropertyDataSource>> GetUserExtraPropertyDataSourceAsync(string extraPropertyConfigCode);
}
