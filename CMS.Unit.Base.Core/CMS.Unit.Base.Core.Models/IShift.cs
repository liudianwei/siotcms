namespace CMS.Unit.Base.Core.Models;

public interface IShift
{
	string Name { get; set; }

	string StartTime { get; set; }

	string EndTime { get; set; }
}
