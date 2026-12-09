using System.Collections.Generic;

namespace CMS.Framework.Models.Hub;

public class ConnectionDispatcher<TCallbackInfo> : List<TCallbackInfo> where TCallbackInfo : CallbackInfo
{
}
