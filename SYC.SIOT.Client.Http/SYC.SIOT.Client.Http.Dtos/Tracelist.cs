namespace SYC.SIOT.Client.Http.Dtos;

public class Tracelist
{
	public string module { get; set; }

	public int code { get; set; }

	public string msg { get; set; }

	public long timespend { get; set; }

	public Submodule_Timespend submodule_timespend { get; set; }
}
