using Ao.Stock.Mirror;

namespace CMS.DataPersistence;

public interface IQueryPathObtained
{
	IQueryTranslateResult? TranslateResult { get; }
}
