using System;
using System.Collections.Generic;

namespace CMS.Framework.Models.ObjectExtending;

[Serializable]
public class CMSExtraPropertyDictionary : Dictionary<string, object?>
{
	public CMSExtraPropertyDictionary()
	{
	}

	public CMSExtraPropertyDictionary(IDictionary<string, object?> dictionary)
		: base(dictionary)
	{
	}
}
