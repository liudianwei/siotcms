using System.Windows.Controls;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;

namespace CMS.Supervisor.Views.Controls;

public partial class BackupManager : UserControl
{
	private BackupManagerViewModel? vm;

	internal BackupManagerViewModel? Vm
	{
		get
		{
			return vm;
		}
		set
		{
			vm = value;
			DataContext = value;
		}
	}

	public BackupManager()
	{
		InitializeComponent();
	}
}
