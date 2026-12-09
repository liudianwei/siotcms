namespace CMS.Unit.DataConfig.Jobs;

public class TableJobInputIdentity
{
	public string? ProjectId { get; set; }

	public string? Database { get; set; }

	public string? Table { get; set; }

	public virtual string Key => $"{ProjectId}_{Database}_{Table}";
}
