using System;
using System.Threading.Tasks;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Unit.Variable.Abstractions;

public class VariableConfigEvents
{
	public event Action<VarTag[]>? OnTagChanged;

	public void RaiseOnTagChanged(VarTag[] tags)
	{
		Task.Run(() =>
		{
			OnTagChanged?.Invoke(tags);
		});
	}
}
