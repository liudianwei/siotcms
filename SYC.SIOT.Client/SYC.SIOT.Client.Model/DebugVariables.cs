namespace SYC.SIOT.Client.Model;

public class DebugVariables
{
	private int _mode;

	private string _value;

	private int _quality;

	private long _time;

	private string _stringTime;

	private string _pduId;

	public int number { get; set; }

	public string name { get; set; }

	public string deviceName { get; set; }

	public string arrayId { get; set; }

	public string type { get; set; }

	public string address { get; set; }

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

	public string desc { get; set; }

	public string value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	public int quality
	{
		get
		{
			return _quality;
		}
		set
		{
			_quality = value;
		}
	}

	public long time
	{
		get
		{
			return _time;
		}
		set
		{
			_time = value;
		}
	}

	public long addTime { get; set; }

	public string stringTime
	{
		get
		{
			return _stringTime;
		}
		set
		{
			_stringTime = value;
		}
	}

	public string pduId
	{
		get
		{
			return _pduId;
		}
		set
		{
			_pduId = value;
		}
	}
}
