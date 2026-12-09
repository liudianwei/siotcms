namespace CMS.Data.Stressing;

public class RestoreOneOperator : IRestoreResult
{
	public bool Succeed { get; set; }

	public int TotalOperatorCount => 1;

	public int FailOperatorCount => (!Succeed) ? 1 : 0;

	public string OperatorName { get; set; }
}
