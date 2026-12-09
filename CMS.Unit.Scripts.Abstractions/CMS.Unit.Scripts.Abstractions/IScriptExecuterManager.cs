using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Grpc.Net.Client;

namespace CMS.Unit.Scripts.Abstractions;

public interface IScriptExecuterManager
{
	event EventHandler? ScriptExecuterReady;

	bool IsScriptExecuterReady();

	IEnumerable<object> GetMsgReponses(string id);

	Task<Guid> ConnectAsync(Uri uri, GrpcChannelOptions options);
}
