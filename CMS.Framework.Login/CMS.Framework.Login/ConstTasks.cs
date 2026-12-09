using System.Threading.Tasks;

namespace CMS.Framework.Login;

internal static class ConstTasks
{
	public static readonly Task<bool> trueTask = Task.FromResult(result: true);
}
