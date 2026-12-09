namespace SYC.SIOT.Client.Http.Dtos;

public class Header
{
	public string cur_module { get; set; }

	public long timespend { get; set; }

	public int code { get; set; }

	public string msg { get; set; }

	public Tracelist[] tracelist { get; set; }
}
