using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Scripts.Abstractions;
using CMS.Unit.Scripts.Models.Entities;
using CMS.Unit.Scripts.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.View;

public class ScriptsProjectResourceService : IScriptsProjectResourceService
{
	private readonly IScriptsResourceRepository _imageRepository;

	private static readonly string[] qutos = new string[13]
	{
		"\\", ".", "[", "]", "(", ")", "?", "*", "$", "|",
		"/", "{", "}"
	};

	public ScriptsProjectResourceService(IScriptsResourceRepository imageRepository)
	{
		_imageRepository = imageRepository;
	}

	public async Task<string?> GetNameAsync(string key)
	{
		return (await _imageRepository.FindAsync(key))?.Name;
	}

	public async Task CreateResourceAsync(string key, string name, byte[] content, ScriptsResourceType type)
	{
		ScriptsResource scriptsResource = await _imageRepository.FindAsync(key);
		if (scriptsResource == null)
		{
			string n = Path.GetFileNameWithoutExtension(name);
			string[] array = qutos;
			foreach (string text in array)
			{
				n = n.Replace(text, "\\" + text);
			}
			string e = Path.GetExtension(name).TrimStart('.');
			List<string> list = (from x in _imageRepository.AsQueryable()
				where EF.Functions.Like(x.Name, $"{n}%.{e}")
				select x.Name).ToList();
			list.RemoveAll((string x) => x != name && !Regex.IsMatch(x, $"({n}[1]*\\.{e})", RegexOptions.Singleline));
			if (list.Count != 0)
			{
				name = string.Concat(n, string.Concat(from x in Enumerable.Range(0, list.Max((string x) => x.Length - e.Length - n.Length))
					select "1"), ".", e);
			}
			await _imageRepository.AddAsync(new ScriptsResource
			{
				Name = name,
				Key = key,
				Content = content,
				Type = type
			});
		}
		else
		{
			scriptsResource.Content = content;
			await _imageRepository.UpdateAsync(scriptsResource);
		}
	}

	public async Task DeleteResourceAsync(string key)
	{
		if (await _imageRepository.FindAsync(key) != null)
		{
			await _imageRepository.DeleteAsync(key);
		}
	}

	public Task<List<ScriptsResource>> GetResourceListAsync(ScriptsResourceType type)
	{
		IQueryable<ScriptsResource> source = _imageRepository.AsQueryable();
		if (type != ScriptsResourceType.All)
		{
			source = source.Where((ScriptsResource x) => (int)(ScriptsResourceType)((int)type & (int)x.Type) != 0);
		}
		return QueryableExtensions.ToListAsync(source.Select((ScriptsResource x) => new ScriptsResource
		{
			Key = x.Key,
			CreateTime = x.CreateTime,
			Name = x.Name,
			Type = type,
			UpdateTime = x.UpdateTime
		}));
	}

	public Task<ScriptsResource?> GetResourceRawAsync(string key, bool offical = false)
	{
		return _imageRepository.FindAsync(key);
	}

	public async Task<byte[]> GetResourceAsync(string key, bool offical = false)
	{
		return ((await _imageRepository.FindAsync(key)) ?? throw new KeyNotFoundException(key)).Content;
	}
}
