using System;

namespace CMS.Framework.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class TransactionalAttribute : Attribute
{
}
