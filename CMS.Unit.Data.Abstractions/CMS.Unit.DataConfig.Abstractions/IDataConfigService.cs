using System;
using System.Threading.Tasks;

namespace CMS.Unit.DataConfig.Abstractions;

public interface IDataConfigService
{
	Task ReorderAsync(Guid parentId, Guid? exceptChildId = null, int? insertedNum = null);

	bool MatchedSpecialCharacters(string str);

	bool MatchedNumberHead(string str);

	bool MatchedFunction(string str);
}
