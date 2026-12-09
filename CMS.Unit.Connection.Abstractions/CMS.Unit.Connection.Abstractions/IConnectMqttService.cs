using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models;

namespace CMS.Unit.Connection.Abstractions;

public interface IConnectMqttService
{
	Task DeleteAsync(IEnumerable<Guid?> ids);

	Task<List<CloudVariableItem>> GetItemsByConnectionItemAsync(long[] connectionItemIds);

	Task<IEnumerable<CloudVariableItem>> GetItemsAsync(Guid?[] ids);

	Task<IEnumerable<CloudVariableItem>> GetAllAsync();

	Task<IEnumerable<CloudVariableItem>> GetItemsByCloudVariableNameAsync(string[] names);

	Task<Stream> ExportAsync(long connectionItemId);

	Task<IEnumerable<CloudVariableItem>> AddOrUpdateCloudVariableItemAsync(List<CloudVariableItem> cloudVariableItems);

	Task<IEnumerable<CloudVariableItem>> AddCloudVariableItemAsync(List<CloudVariableItem> cloudVariableItems);

	Task<IEnumerable<CloudVariableItem>> UpdateCloudVariableItemAsync(List<CloudVariableItem> cloudVariableItems);

	void Start();

	void ExitService();

	bool IsManaged();

	UpCloudServiceOptions GetUpCloudServiceOptions();
}
