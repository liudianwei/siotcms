using System.Threading.Tasks;
using Structing.Core;

namespace SYC.Plugin.Annotations;

public interface IModuleInit
{
	Task InitAsync(IReadyContext context);
}
