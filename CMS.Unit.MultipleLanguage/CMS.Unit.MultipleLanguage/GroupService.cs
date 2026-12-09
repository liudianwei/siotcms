using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;

namespace CMS.Unit.MultipleLanguage;

public class GroupService : IGroupService
{
	private readonly IGroupRepository _groupRepository;

	private readonly IPageRepository _pageRepository;

	public GroupService(IGroupRepository groupRepository, IPageRepository pageRepository)
	{
		_groupRepository = groupRepository;
		_pageRepository = pageRepository;
	}

	public async Task<List<Group>> GetGroupChildrenAsync(long id)
	{
		return await _groupRepository.FindChildrenAsync(id);
	}

	public async Task ReorderAsync(long parentId, long? exceptChildId = null, int? insertedNum = null)
	{
		IEnumerable<Group> enumerable = ((!exceptChildId.HasValue) ? (await _groupRepository.FindChildrenAsync(parentId)) : (await _groupRepository.FindChildrenAsync(parentId)).Where((Group o) => o.Id != exceptChildId));
		IEnumerable<Group> groups = enumerable;
		IEnumerable<Page> enumerable2 = ((!exceptChildId.HasValue) ? (await _pageRepository.GetPagesByGroupId(parentId)) : (await _pageRepository.GetPagesByGroupId(parentId)).Where((Page o) => o.Id != exceptChildId));
		IEnumerable<Page> pages = enumerable2;
		var orderedEnumerable = from o in groups.Select((Group obj) => new
			{
				Id = obj.Id,
				Sort = obj.Sort,
				Type = 1
			}).Concat(pages.Select((Page page) => new
			{
				Id = page.Id,
				Sort = page.Sort,
				Type = 2
			}))
			orderby o.Sort
			select o;
		int num = 0;
		foreach (var item in orderedEnumerable)
		{
			num++;
			if (insertedNum.HasValue && num == insertedNum.Value)
			{
				num++;
			}
			if (item.Sort == num)
			{
				continue;
			}
			if (item.Type == 1)
			{
				groups.First((Group o) => o.Id == item.Id).Sort = num;
			}
			else if (item.Type == 2)
			{
				pages.First((Page o) => o.Id == item.Id).Sort = num;
			}
		}
		await _groupRepository.UpdateRangeAsync(groups);
		await _pageRepository.UpdateRangeAsync(pages);
	}

	public async Task<Group> AddGroupAsync(long parentId, string name, int sort)
	{
		Group groupParent = await _groupRepository.FindAsync(parentId);
		if (parentId != 0L && groupParent == null)
		{
			throw new Exception("Parent group is not found!");
		}
		await ReorderAsync(parentId, null, sort);
		Group group = new Group
		{
			Name = name,
			Level = ((groupParent != null) ? (groupParent.Level + 1) : 0),
			ParentId = parentId,
			CreateDateTime = DateTime.Now,
			Sort = sort
		};
		await _groupRepository.AddAsync(group);
		return group;
	}

	public async Task EditGroupAsync(long id, string name)
	{
		Group obj = await _groupRepository.FindAsync(id);
		if (obj == null)
		{
			throw new Exception("Group is not found!");
		}
		obj.Name = name;
		await _groupRepository.UpdateAsync(obj);
	}

	public async Task DeleteGroupAsync(long id)
	{
		foreach (Page item in await _pageRepository.GetPagesByGroupId(id))
		{
			await _pageRepository.DeleteAsync(item);
		}
		await _groupRepository.DeleteAsync(id);
	}

	public async Task Sort(NodeType nodeType, long id, int sort, long? parentId = null)
	{
		if (parentId.HasValue && parentId == id)
		{
			return;
		}
		switch (nodeType)
		{
		case NodeType.Group:
		{
			Group group = await _groupRepository.FindAsync(id);
			if (group == null)
			{
				break;
			}
			if (parentId.HasValue)
			{
				bool loop = false;
				Group parentGroup = await _groupRepository.FindAsync(parentId.Value);
				while (parentGroup != null && parentGroup.Id != 0L)
				{
					if (parentGroup.Id == id)
					{
						loop = true;
						break;
					}
					parentGroup = await _groupRepository.FindAsync(parentGroup.ParentId);
				}
				if (loop)
				{
					parentGroup = await _groupRepository.FindAsync(parentId.Value);
					if (parentGroup != null)
					{
						parentGroup.ParentId = group.ParentId;
						parentGroup.Sort = group.Sort;
						group.ParentId = parentId.Value;
						await ReorderAsync(group.ParentId, group.Id, sort);
						group.Sort = sort;
						await _groupRepository.UpdateRangeAsync(new Group[2] { parentGroup, group });
					}
				}
				else
				{
					long prevParentId = group.ParentId;
					group.ParentId = parentId.Value;
					await ReorderAsync(group.ParentId, group.Id, sort);
					group.Sort = sort;
					await _groupRepository.UpdateAsync(group);
					await ReorderAsync(prevParentId);
				}
			}
			else
			{
				await ReorderAsync(group.ParentId, group.Id, sort);
				group.Sort = sort;
				await _groupRepository.UpdateAsync(group);
			}
			break;
		}
		case NodeType.Page:
		{
			Page page = await _pageRepository.FindAsync(id);
			if (page != null)
			{
				if (parentId.HasValue)
				{
					page.GroupId = parentId.Value;
				}
				await ReorderAsync(page.GroupId, page.Id, sort);
				page.Sort = sort;
				await _pageRepository.UpdateAsync(page);
			}
			break;
		}
		}
	}
}
