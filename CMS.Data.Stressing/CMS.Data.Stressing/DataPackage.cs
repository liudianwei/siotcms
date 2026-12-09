using System;
using System.Threading.Tasks;
using CMS.Project;

namespace CMS.Data.Stressing;

public abstract class DataPackage : DataStore
{
	internal Action<RestoreStepEventArgs> stepEventRaise;

	public PathInfo PathInfo { get; }

	public string OriginProjectId { get; set; }

	public CMS.Project.Project Project { get; set; }

	public abstract DataTypes Type { get; }

	public bool All { get; set; }

	protected DataPackage(string id, string name, PathInfo pathInfo)
		: base(id, name)
	{
		PathInfo = pathInfo;
	}

	public abstract Task ClearAsync(IServiceProvider provider);

	public abstract Task BackupAsync(IServiceProvider provider);

	public virtual Task BackupAsync(IServiceProvider provider, BackupMode mode)
	{
		return BackupAsync(provider);
	}

	public abstract Task<RestoreResultItem> RestoreAsync(IServiceProvider provider);

	public virtual Task<RestoreResultItem> RestoreAsync(IServiceProvider provider, RestoreMode mode)
	{
		return RestoreAsync(provider);
	}

	protected void RaiseStep(string msg)
	{
		stepEventRaise?.Invoke(new RestoreStepEventArgs(Id, Name, msg, DateTime.Now));
	}
}
