using System;

namespace CMS.HotPlug.Manager.Models;

public class Progress
{
	public int Total { get; set; }

	public int Current { get; set; }

	public double Percentage
	{
		get
		{
			if (!IsFinished)
			{
				if (Total != 0)
				{
					return Math.Round((double)Current / (double)Total * 100.0);
				}
				return 0.0;
			}
			return 100.0;
		}
	}

	public bool IsFinished { get; set; }

	public string? Description { get; set; }
}
