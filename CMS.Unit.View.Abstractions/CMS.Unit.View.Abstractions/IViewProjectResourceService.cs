using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.View.Models.Entities;

namespace CMS.Unit.View.Abstractions;

public interface IViewProjectResourceService
{
	Task CreateResourceAsync(string key, string name, byte[] contentBytes, ViewResourceType type);

	Task DeleteResourceAsync(string key);

	Task<byte[]> GetResourceAsync(string key, bool offical = false);

	Task<List<ViewResource>> GetResourceListAsync(ViewResourceType type);

	Task<List<ViewResource>> SearchResourceListAsync(string? key, ViewResourceType type);

	Task<string?> GetNameAsync(string key);

	Task<ViewResource?> GetResourceRawAsync(string key, bool offical = false);

	Task<bool> UpdateResourceAsync(string key, byte[] content, bool offical = false);

	Task<bool> UpdateNameAsync(string key, string name);
}
