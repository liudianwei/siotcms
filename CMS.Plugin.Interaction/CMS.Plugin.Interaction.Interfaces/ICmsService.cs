using System.Text.Json;
using System.Threading.Tasks;

namespace CMS.Plugin.Interaction.Interfaces;

public interface ICmsService
{
	JsonDocument GetViewDefaultContent();

	Task<JsonDocument?> GetViewContentAsync(long id);

	Task<bool> SaveViewContentAsync(long id, JsonDocument content);
}
