using System.Collections.Generic;

namespace CMS.Framework.Models.ObjectExtending;

public class CMSExtraPropertyValidationContext<T>
{
	public T Id { get; set; }

	public IHasCMSExtraProperties Item { get; set; }

	public List<IHasCMSExtraProperties>? All { get; set; }

	public bool FromImport { get; set; }

	public CMSExtraPropertyValidationContext(T id, IHasCMSExtraProperties current, List<IHasCMSExtraProperties>? all, bool fromImport)
		: this(current)
	{
		Id = id;
		Item = current;
		All = all;
		FromImport = fromImport;
	}

	public CMSExtraPropertyValidationContext(IHasCMSExtraProperties current)
	{
		Item = current;
	}
}
