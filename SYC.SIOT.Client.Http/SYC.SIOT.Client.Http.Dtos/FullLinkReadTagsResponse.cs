namespace SYC.SIOT.Client.Http.Dtos;

public class FullLinkReadTagsResponse<T>
{
	public Header header { get; set; }

	public T body { get; set; }
}
