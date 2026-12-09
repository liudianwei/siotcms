using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models;
using CMS.Unit.View.Models.Entities;
using CMS.Unit.View.Repository.Abstractions;

namespace CMS.Unit.View;

public class ViewPermissionService : IViewPermissionService
{
	private readonly IViewInfoRepository _infoRepository;

	private readonly IViewNodeRepository _nodeRepository;

	public ViewPermissionService(IViewInfoRepository infoRepository, IViewNodeRepository nodeRepository)
	{
		_infoRepository = infoRepository;
		_nodeRepository = nodeRepository;
	}

	public async Task<AuthPermissionCollection[]> GetAuthPermissionAsync()
	{
		List<AuthPermissionCollection> auths = new List<AuthPermissionCollection>();
		IEnumerable<ViewNode> nodes = await _nodeRepository.GetAllAsync();
		foreach (ViewInfo info in await _infoRepository.GetAllAsync())
		{
			ViewNode viewNode = nodes.FirstOrDefault((ViewNode x) => x.Id == info.Id);
			if (viewNode == null)
			{
				continue;
			}
			List<AuthPermission> list = new List<AuthPermission>();
			List<AuthPermission> list2 = new List<AuthPermission>
			{
				new AuthPermission
				{
					Name = viewNode.Name,
					Key = viewNode.Id.ToString()
				}
			};
			if (info.Permissions != null)
			{
				ControlPermissionRoot[] array = JsonSerializer.Deserialize<ControlPermissionRoot[]>(info.Permissions);
				if (array != null)
				{
					ControlPermissionRoot[] array2 = array;
					foreach (ControlPermissionRoot control in array2)
					{
						if (control.Subs == null)
						{
							list.Add(new AuthPermission
							{
								Name = control.Name,
								Key = control.Key
							});
							continue;
						}
						list.AddRange(control.Subs.Select((ControlPermission p) => new AuthPermission
						{
							Key = p.Key,
							Name = control.Name + "-" + p.Name
						}));
					}
				}
			}
			auths.Add(new AuthPermissionCollection
			{
				Menu = list2.ToArray(),
				Content = list.ToArray()
			});
		}
		return auths.ToArray();
	}

	public async Task<string[]> GetUsingModulesAsync()
	{
		List<string> modules = new List<string>();
		ViewInfo[] array = await (from p in _infoRepository.AsQueryable()
			where p.Permissions != null
			select p).ToArrayAsync();
		for (int num = 0; num < array.Length; num++)
		{
			ControlPermissionRoot[] array2 = JsonSerializer.Deserialize<ControlPermissionRoot[]>(array[num].Permissions);
			if (array2 != null)
			{
				modules.AddRange(from p in array2
					where p.Subs != null
					select p.Name);
			}
		}
		return modules.Distinct().ToArray();
	}
}
