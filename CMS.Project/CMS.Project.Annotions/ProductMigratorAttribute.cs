using System;

namespace CMS.Project.Annotions;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class ProductMigratorAttribute : Attribute
{
}
