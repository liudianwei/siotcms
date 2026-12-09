using System;

namespace CMS.Unit.RuntimeValue.Abstractions;

public class ClientChangedEventArgs : EventArgs
{
	public ClientInfo Info { get; }

	public ClientChangedEventArgs(ClientInfo info)
	{
		Info = info;
	}
}
