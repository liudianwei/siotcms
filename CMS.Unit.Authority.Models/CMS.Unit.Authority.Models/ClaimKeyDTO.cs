using System.Collections.Generic;
using System.Linq;

namespace CMS.Unit.Authority.Models;

public class ClaimKeyDTO
{
	/// <summary>
	/// 左边列表权限
	/// </summary>
	public List<string> Left { get; set; }

	/// <summary>
	/// 右边列表权限
	/// </summary>
	public List<string> Right { get; set; }

	/// <summary>
	/// 是否拥有所有权限
	/// </summary>
	public bool All { get; set; }

	public ClaimKeyDTO()
	{
		Left = new List<string>();
		Right = new List<string>();
	}

	public void AddRange(ClaimKeyDTO add)
	{
		if (add.Left.Count > 0)
		{
			Left.AddRange(add.Left);
			Left = Left.Distinct().ToList();
		}
		if (add.Right.Count > 0)
		{
			Right.AddRange(add.Right);
			Right = Right.Distinct().ToList();
		}
	}

	public void RemoveRange(ClaimKeyDTO remove)
	{
		if (remove.Left.Count > 0)
		{
			Left = Left.Except(remove.Left).ToList();
		}
		if (remove.Right.Count > 0)
		{
			Right = Right.Except(remove.Right).ToList();
		}
	}
}
