using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 批量添加变量
/// </summary>
public class VarBatchAddDto
{
	/// <summary>
	/// 变量模板
	/// </summary>
	public VarTagUpdateWithHistoricDTO Template { get; set; }

	/// <summary>
	/// 批量添加数量
	/// </summary>
	public int Number { get; set; }

	/// <summary>
	/// 前端的变量缓存信息
	/// </summary>
	public IList<VarTagUpdateWithHistoricDTO>? ClientVariables { get; set; }

	/// <summary>
	///
	/// </summary>
	/// <param name="dbTags"></param>
	/// <param name="maxSort"></param>
	/// <param name="names"></param>
	/// <param name="number"></param>
	/// <param name="leftPart"></param>
	public void Process(VarTag[] dbTags, out int maxSort, out HashSet<string> names, out long number, out string leftPart)
	{
		ClientVariables = ClientVariables ?? new List<VarTagUpdateWithHistoricDTO>();
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<long> hashSet2 = new HashSet<long>();
		int num = 0;
		foreach (VarTagUpdateWithHistoricDTO clientVariable in ClientVariables)
		{
			hashSet2.Add(clientVariable.Id);
			hashSet.Add(clientVariable.Name);
			if (clientVariable.Sort > num)
			{
				num = clientVariable.Sort;
			}
		}
		foreach (VarTag varTag in dbTags)
		{
			if (!hashSet2.Contains(varTag.Id))
			{
				hashSet2.Add(varTag.Id);
				hashSet.Add(varTag.Name);
				if (varTag.Sort > num)
				{
					num = varTag.Sort;
				}
			}
		}
		maxSort = Math.Max(num, 0);
		names = hashSet;
		string text = Regex.Matches(Template.Name, "\\d+$").LastOrDefault()?.Value ?? string.Empty;
		if (!long.TryParse(text, out number))
		{
			number = 0L;
		}
		leftPart = Template.Name.Substring(0, Template.Name.Length - text.Length);
	}
}
