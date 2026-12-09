using System;

namespace CMS.Plugin.View.Models;

public class ViewStructItem
{
	public string? Name { get; set; }

	public string? Key { get; set; }

	public DateTime CreateTime { get; set; }

	public bool Enable { get; set; } = true;
}
