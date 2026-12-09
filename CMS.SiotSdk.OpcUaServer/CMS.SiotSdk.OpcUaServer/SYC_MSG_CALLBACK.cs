using System;

namespace CMS.SiotSdk.OpcUaServer;

public delegate void SYC_MSG_CALLBACK(IntPtr handle, int type, string msg, uint len, IntPtr context);
