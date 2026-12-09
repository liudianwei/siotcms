using CMS.Framework.Authorization.Enums;

namespace CMS.Framework.Authorization.Models.DTOs;

public interface ICheckable<T>
{
	(AuthorizeResult, string?) Check(T checklist);
}
