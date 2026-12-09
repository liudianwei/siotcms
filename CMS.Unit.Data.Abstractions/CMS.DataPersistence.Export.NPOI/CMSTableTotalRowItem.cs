using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

namespace CMS.DataPersistence.Export.NPOI;

public class CMSTableTotalRowItem
{
	public CMSTableTotalRowMode Calculation { get; set; }

	public string Name { get; set; }

	public List<CMSTableTotalRowRef> Refs { get; set; }

	public static CMSTableTotalRowItem FromWebJson(JsonObject json)
	{
		return new CMSTableTotalRowItem
		{
			Name = json["name"].ToString(),
			Calculation = CMSTableTotalRow.ParseMode(json["calculation"].ToString()),
			Refs = (from x in json["columnOptionList"].AsArray()
				select CMSTableTotalRowRef.FromWebJson(x.AsObject())).ToList()
		};
	}
}
