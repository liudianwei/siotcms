namespace SYC.SIOT.Client.Model;

public class DebugMessage
{
	private int _mode;

	private int _direction;

	private int _errorCode;

	public string deviceName { get; set; }

	public int mode
	{
		get
		{
			return _mode;
		}
		set
		{
			_mode = value;
		}
	}

	public int direction
	{
		get
		{
			return _direction;
		}
		set
		{
			_direction = value;
		}
	}

	public string desc { get; set; }

	public string msg { get; set; }

	public int errorCode
	{
		get
		{
			return _errorCode;
		}
		set
		{
			_errorCode = value;
		}
	}

	public string proModel { get; set; }

	public long time { get; set; }

	public string stringTime { get; set; }
}
