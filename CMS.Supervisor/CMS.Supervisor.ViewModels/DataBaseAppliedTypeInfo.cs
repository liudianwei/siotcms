using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;
using CMS.Supervisor.Models;

namespace CMS.Supervisor.ViewModels;

public class DataBaseAppliedTypeInfo
{
	public ServerDataBaseAppliedType Type
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public string Name { get; set; }

	public string ToolTips { get; set; }

	public BitmapImage ImageSource { get; set; }
}
