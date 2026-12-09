using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models.Entities;
using CMS.Unit.View.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.View;

public class ViewProjectResourceService : IViewProjectResourceService
{
	private readonly IViewResourceRepository _imageRepository;

	private static readonly string[] qutos = new string[13]
	{
		"\\", ".", "[", "]", "(", ")", "?", "*", "$", "|",
		"/", "{", "}"
	};

	public ViewProjectResourceService(IViewResourceRepository imageRepository)
	{
		_imageRepository = imageRepository;
	}

	public async Task<string?> GetNameAsync(string key)
	{
		return (await _imageRepository.FindAsync(key))?.Name;
	}

	public async Task CreateResourceAsync(string key, string name, byte[] content, ViewResourceType type)
	{
		ViewResource viewResource = await _imageRepository.FindAsync(key);
		if (viewResource == null)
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
			await _imageRepository.AddAsync(new ViewResource
			{
				Name = name,
				Key = key,
				Content = content,
				Type = type
			});
		}
		else
		{
			viewResource.Content = content;
			await _imageRepository.UpdateAsync(viewResource);
		}
	}

	public async Task DeleteResourceAsync(string key)
	{
		if (await _imageRepository.FindAsync(key) != null)
		{
			await _imageRepository.DeleteAsync(key);
		}
	}

	public Task<List<ViewResource>> GetResourceListAsync(ViewResourceType type)
	{
		IQueryable<ViewResource> source = _imageRepository.AsQueryable();
		if (type != ViewResourceType.All)
		{
			source = source.Where((ViewResource x) => (int)(ViewResourceType)((int)type & (int)x.Type) != 0);
		}
		return EntityFrameworkQueryableExtensions.ToListAsync(source.Select((ViewResource x) => new ViewResource
		{
			Key = x.Key,
			CreateTime = x.CreateTime,
			Name = x.Name,
			Type = x.Type,
			UpdateTime = x.UpdateTime
		}));
	}

	public Task<ViewResource?> GetResourceRawAsync(string key, bool offical = false)
	{
		return _imageRepository.FindAsync(key);
	}

	public async Task<byte[]> GetResourceAsync(string key, bool offical = false)
	{
		return ((await _imageRepository.FindAsync(key)) ?? throw new KeyNotFoundException(key)).Content;
	}

	public Task<List<ViewResource>> SearchResourceListAsync(string? key, ViewResourceType type)
	{
		IQueryable<ViewResource> source = _imageRepository.AsQueryable();
		if (!string.IsNullOrEmpty(key))
		{
			source = source.Where((ViewResource x) => EF.Functions.Like(x.Name, $"%{key}%"));
		}
		if (type != ViewResourceType.All)
		{
			source = source.Where((ViewResource x) => (int)(ViewResourceType)((int)type & (int)x.Type) != 0);
		}
		return EntityFrameworkQueryableExtensions.ToListAsync(source.Select((ViewResource x) => new ViewResource
		{
			Key = x.Key,
			CreateTime = x.CreateTime,
			Name = x.Name,
			Type = x.Type,
			UpdateTime = x.UpdateTime
		}));
	}

	public Task<bool> UpdateResourceAsync(string key, byte[] content, bool offical = false)
	{
		ViewResource viewResource = (from x in _imageRepository.AsQueryable().AsTracking()
			where x.Key == key
			select x).FirstOrDefault();
		if (viewResource == null)
		{
			return Task.FromResult(result: false);
		}
		viewResource.Content = content;
		viewResource.UpdateTime = DateTime.Now;
		_imageRepository.SaveChanged();
		return Task.FromResult(result: true);
	}

	public Task<bool> UpdateNameAsync(string key, string name)
	{
		ViewResource viewResource = (from x in _imageRepository.AsQueryable().AsTracking()
			where x.Key == key
			select x).FirstOrDefault();
		if (viewResource == null)
		{
			return Task.FromResult(result: false);
		}
		viewResource.Name = name;
		viewResource.UpdateTime = DateTime.Now;
		_imageRepository.SaveChanged();
		return Task.FromResult(result: true);
	}
}
