namespace CMS.Unit.Connection.Models.Dtos.Apis.Executions;

public class RetryResult<T>
{
	public T Source { get; set; }

	public RetryResultType Result { get; set; }
}
