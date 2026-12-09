namespace CMS.Framework.Models;

public sealed class ErrorInfo : BaseErrorInfo
{
	public ExceptionReport? Exception { get; set; }
}
