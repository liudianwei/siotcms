using System;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class ForeginKeyRequest : IEquatable<ForeginKeyRequest>
{
	public string SourceDataSetId { get; set; }

	public string SourceField { get; set; }

	public string SourceFieldFunc { get; set; }

	public string SourceAlias { get; set; }

	public string DestinationField { get; set; }

	public string DestinationFieldFunc { get; set; }

	public string DestAlias { get; set; }

	public override int GetHashCode()
	{
		return HashCode.Combine(SourceDataSetId, SourceField, DestinationField, SourceFieldFunc, DestinationFieldFunc);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as ForeginKeyRequest);
	}

	public bool Equals(ForeginKeyRequest other)
	{
		if (other.SourceField == SourceField && other.DestinationField == DestinationField && other.SourceDataSetId == SourceDataSetId && other.SourceFieldFunc == SourceFieldFunc)
		{
			return other.DestinationFieldFunc == DestinationFieldFunc;
		}
		return false;
	}
}
