using System;
using System.Linq.Expressions;
using LiteDB;

namespace CMS.Supervisor;

public class AppDataRepository
{
	private readonly LiteDatabase _database;

	public AppDataRepository(LiteDatabase database)
	{
		_database = database;
	}

	public T GetSetting<T>()
	{
		return GetSetting<T>(null);
	}

	public T GetSetting<T>(string? key = null)
	{
		T settingWithoutCreate = GetSettingWithoutCreate<T>(key);
		if (settingWithoutCreate == null)
		{
			return Activator.CreateInstance<T>();
		}
		return settingWithoutCreate;
	}

	public T? GetSettingWithoutCreate<T>(string? key = null)
	{
		key = key ?? typeof(T).Name;
		AppSettingItem<BsonValue> appSettingItem = _database.GetCollection<AppSettingItem<BsonValue>>("settings", (BsonAutoId)10).FindOne((Expression<Func<AppSettingItem<BsonValue>, bool>>)((AppSettingItem<BsonValue> x) => x.Key == key));
		if (appSettingItem == null || appSettingItem.Value == null)
		{
			return default;
		}
		return BsonMapper.Global.Deserialize<T>(appSettingItem.Value);
	}

	public void SaveSetting<T>(T value)
	{
		string key = typeof(T).Name;
		ILiteCollection<AppSettingItem<BsonValue>> collection = _database.GetCollection<AppSettingItem<BsonValue>>("settings", (BsonAutoId)10);
		AppSettingItem<BsonValue> appSettingItem = collection.FindOne((Expression<Func<AppSettingItem<BsonValue>, bool>>)((AppSettingItem<BsonValue> x) => x.Key == key));
		if (appSettingItem == null)
		{
			collection.Insert(new AppSettingItem<BsonValue>
			{
				Key = key,
				Value = BsonMapper.Global.Serialize<T>(value)
			});
		}
		else
		{
			appSettingItem.Value = BsonMapper.Global.Serialize<T>(value);
			collection.Update(appSettingItem);
		}
	}
}
