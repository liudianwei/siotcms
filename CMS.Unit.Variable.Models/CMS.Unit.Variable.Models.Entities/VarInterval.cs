using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Variable.Models.Entities;

public class VarInterval : TimeEntityBase
{
	[Key]
	public int Id { get; set; }

	public int TunnelId { get; set; }

	public int Interval { get; set; }

	public int Sort { get; set; }

	public bool Enable { get; set; }

	public static VarInterval[] GetDefaultIntervals(int tunnelId)
	{
		return new VarInterval[3]
		{
			new VarInterval
			{
				TunnelId = tunnelId,
				Enable = true,
				Sort = 0,
				Interval = 100
			},
			new VarInterval
			{
				TunnelId = tunnelId,
				Enable = true,
				Sort = 1,
				Interval = 500
			},
			new VarInterval
			{
				TunnelId = tunnelId,
				Enable = true,
				Sort = 2,
				Interval = 1000
			}
		};
	}
}
