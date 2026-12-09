using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.MultipleLanguage.Models;

namespace CMS.Unit.MultipleLanguage.Repository.Abstractions;

public interface ILanguageListRepository : IRepository<LanguageList>
{
	Task<LanguageList?> GetLanguageListAsync(string LanguageType);

	Task<LanguageList?> GetLanguageListAsync(string LanguageType, bool Enable);
}
