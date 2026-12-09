using System.Collections.Generic;

namespace SYC.SIOT.Client.Model;

public class SiotPdu
{
	private long _curCollectPeriod;

	private long _minCollectPeriod;

	private long _maxCollectPeriod;

	private long _avgCollectPeriod;

	public int pduSize { get; set; }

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

	public List<SiotPduCollection> pdu { get; set; }
}
