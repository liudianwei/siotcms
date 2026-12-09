using System;

namespace CMS.SiotSdk.Core;

public delegate void SYC_MSG_CALLBACK(IntPtr handle, int type, IntPtr msg, uint len, IntPtr context);
