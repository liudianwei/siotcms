using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Scripts.Models.Entities;

namespace CMS.Unit.Scripts.Abstractions;

public interface IScriptsProjectResourceService
{
	Task CreateResourceAsync(string key, string name, byte[] contentBytes, ScriptsResourceType type);

	Task DeleteResourceAsync(string key);

	Task<byte[]> GetResourceAsync(string key, bool offical = false);

	Task<List<ScriptsResource>> GetResourceListAsync(ScriptsResourceType type);

	Task<string?> GetNameAsync(string key);

	Task<ScriptsResource?> GetResourceRawAsync(string key, bool offical = false);
}
