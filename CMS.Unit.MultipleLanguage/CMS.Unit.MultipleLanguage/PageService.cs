using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;

namespace CMS.Unit.MultipleLanguage;

public class PageService : IPageService
{
	private readonly IPageRepository _pageRepository;

	private readonly IGroupService _groupService;

	public PageService(IPageRepository pageRepository, IGroupService groupService)
	{
		_pageRepository = pageRepository;
		_groupService = groupService;
	}

	public async Task<List<Page>> GetPagesByGroupIdAsync(long groupId)
	{
		return await _pageRepository.GetPagesByGroupId(groupId);
	}

	public async Task<Page> AddPageAsync(long groupId, string name, int sort)
	{
		await _groupService.ReorderAsync(groupId, null, sort);
		Page page = new Page
		{
			GroupId = groupId,
			Name = name,
			Sort = sort
		};
		await _pageRepository.AddAsync(page);
		return page;
	}

	public async Task EditPageAsync(long id, string name)
	{
		Page page = await _pageRepository.FindAsync(id);
		if (page == null)
		{
			throw new Exception("Page is not found!");
		}
		page.Name = name;
		await _pageRepository.UpdateAsync(page);
	}

	public async Task DeletePageAsync(long id)
	{
		await _pageRepository.DeleteAsync(id);
	}
}
