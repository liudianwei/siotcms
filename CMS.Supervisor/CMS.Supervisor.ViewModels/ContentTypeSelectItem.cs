using Ao.Lang.Runtime;

namespace CMS.Supervisor.ViewModels;

public class ContentTypeSelectItem
{
	public ILangStrBox LangBox { get; }

	public ScreenContentTypes ScreenContentType { get; }

	public ContentTypeSelectItem(ILangStrBox langBox, ScreenContentTypes screenContentType)
	{
		LangBox = langBox;
		ScreenContentType = screenContentType;
	}
}
