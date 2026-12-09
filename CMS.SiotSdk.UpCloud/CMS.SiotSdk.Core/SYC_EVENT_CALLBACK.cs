using System;

namespace CMS.SiotSdk.Core;

public delegate void SYC_EVENT_CALLBACK(IntPtr handle, int events, string msg, int errorcode, IntPtr context);
