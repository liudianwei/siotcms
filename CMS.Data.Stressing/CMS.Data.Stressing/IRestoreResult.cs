namespace CMS.Data.Stressing;

public interface IRestoreResult
{
	string OperatorName { get; }

	int TotalOperatorCount { get; }

	int FailOperatorCount { get; }
}
