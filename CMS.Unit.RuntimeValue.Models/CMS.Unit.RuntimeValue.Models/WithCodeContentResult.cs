namespace CMS.Unit.RuntimeValue.Models;

public class WithCodeContentResult<TCodeType, TContentType>
{
	public TCodeType Code { get; set; }

	public TContentType Content { get; set; }
}
