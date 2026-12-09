using System;
using CMS.SIOT;

namespace CMS.Plugin.RuntimeVariable;

internal readonly record struct ProcessSiotWorkItem(string TraceId, SIOTChangeRequest Request, DateTime ReceivedAt);
