using System.IO;
using System.Threading.Tasks;
using CMS.Plugin.View.Models;

namespace CMS.Plugin.View.Services;

public interface IViewImageGalleryService
{
	Task<ViewImageTreeGroupDTO> CreateGroupAsync(string groupKey, string groupName);

	Task<ViewImageTreeItemDTO> CreateImageAsync(string group, string sourceFilePath);

	Task DeleteGroupAsync(string group);

	Task DeleteGroupFileAsync(string group, string file);

	string GetGroupFile(string group, string file);

	Task<ViewImageTreeGroupDTO> RenameGroupAsync(string group, string newName);

	Task<ViewImageTreeItemDTO?> RenameGroupFileAsync(string group, string file, string newName);

	Task<ViewImageTreeItem[]> SearchImageAsync(string? groupPath, string? keyword);

	ViewStructInfo GetStruct(string? group, string? keyword);

	Task<Stream> ExportGroupFileAsync(string? group);

	Task<int> ImportGroupFileAsync(string? group, Stream stream);
}
