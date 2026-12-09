using System;
using CMS.Framework.Authorization.Enums;

namespace CMS.Framework.Authorization.Models.DTOs;

public class SlmCheckResponseDTO<T, V> : SlmResponseDTO<T> where T : ICheckable<V>
{
	[Obsolete("Generic class must use Check(V checklist) method instead", true)]
	public new (AuthorizeResult, string?) Check()
	{
		throw new NotImplementedException();
	}

	public (AuthorizeResult, string?) Check(V checklist)
	{
		(AuthorizeResult, string) result = base.Check();
		if (result.Item1 != AuthorizeResult.Success)
		{
			return result;
		}
		T data = Data;
		if (data == null)
		{
			return (AuthorizeResult.Success, string.Empty);
		}
		return data.Check(checklist);
	}
}
