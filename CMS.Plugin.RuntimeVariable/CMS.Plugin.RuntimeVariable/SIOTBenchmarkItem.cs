using System;
using System.Collections.Generic;
using CMS.Unit.RuntimeValue;

namespace CMS.Plugin.RuntimeVariable;

public readonly struct SIOTBenchmarkItem(DateTime time, IDictionary<string, SiotTagValue> datas)
{
	public readonly DateTime Time = time;

	public readonly IDictionary<string, SiotTagValue> Datas = datas;
}
