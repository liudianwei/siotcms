namespace CMS.Plugin.DataMiningTry.Services;

public interface IDataMiningStore
{
	MiningRecordModel? Read(string sessionId);

	void Store(MiningRecordModel records);

	bool Has(string session);

	void Clear();

	string[] All();
}
