using SYC.SIOT.Client.Http.Dtos;

namespace CMS.Unit.Connection.Models;

public class FullLinkReadTagsResponseExtend : FullLinkReadTagsResponse<WriteTagsResponse>
{
	public string cmd { get; set; }

	public string traceId { get; set; }

	public string requestId { get; set; }
}
