namespace CMS.Unit.Connection.Models.Dtos.DiagramQueries;

public class ForeignKeyDto
{
	public long SourceDataSetId { get; set; }

	public string SourceField { get; set; }

	public string SourceFieldFunc { get; set; }

	public string SourceAlias { get; set; }

	public string DestinationField { get; set; }

	public string DestinationFieldFunc { get; set; }

	public string DestAlias { get; set; }
}
