using System;
using CMS.Framework.Authorization.Enums;

namespace CMS.Framework.Authorization.Models;

public struct VisitInfo : IEquatable<VisitInfo>
{
	public VisitType VisitType { get; }

	public long VisitTime { get; }

	public VisitInfo(VisitType visitType, long visitTime)
	{
		VisitType = visitType;
		VisitTime = visitTime;
	}

	public bool Equals(VisitInfo other)
	{
		return VisitType.Equals(other.VisitType);
	}
}
