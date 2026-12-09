using System.Collections.Generic;

namespace SYC.SIOT.Client.Model;

public class SiotPduCollection
{
	private long _collectTimestamp;

	private long _curCollectPeriod;

	private long _minCollectPeriod;

	private long _maxCollectPeriod;

	private long _avgCollectPeriod;

	public string pduId { get; set; }

	public string variableGroups { get; set; }

	public long collectTimestamp
	{
		get
		{
			return _collectTimestamp;
		}
		set
		{
			_collectTimestamp = value;
		}
	}

	public long curCollectPeriod
	{
		get
		{
			return _curCollectPeriod;
		}
		set
		{
			_curCollectPeriod = value;
		}
	}

	public long minCollectPeriod
	{
		get
		{
			return _minCollectPeriod;
		}
		set
		{
			_minCollectPeriod = value;
		}
	}

	public long avgCollectPeriod
	{
		get
		{
			return _avgCollectPeriod;
		}
		set
		{
			_avgCollectPeriod = value;
		}
	}

	public long maxCollectPeriod
	{
		get
		{
			return _maxCollectPeriod;
		}
		set
		{
			_maxCollectPeriod = value;
		}
	}

	public List<SiotPduVariable> variableList { get; set; }
}
