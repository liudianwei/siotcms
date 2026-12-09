using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Variable.Models.Entities;

public class VarHeartbeat : TimeEntityBase
{
	[Key]
	public int Id { get; set; }

	public string Name { get; set; }

	public int Interval { get; set; }

	public bool Enabled { get; set; }

	public VarHeartbeatConfig[] Config { get; set; }
}
