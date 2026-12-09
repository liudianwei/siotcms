using System.Windows;
using System.Windows.Controls;
using Wpf.Ui.Common;
using Wpf.Ui.Controls;
using Wpf.Ui.Controls.Interfaces;

namespace CMS.Supervisor.Views.Controls;

public class LangBreadcrumb : Breadcrumb
{
	protected override void OnNavigated(INavigation sender, RoutedNavigationEventArgs e)
	{
		INavigation navigation = ((Breadcrumb)this).Navigation;
		INavigationItem val = ((navigation != null) ? navigation.Current : null);
		if (val != null)
		{
			LangExtensions.BindLang((FrameworkElement)(object)this, Breadcrumb.CurrentProperty, "App:" + val.PageTag, (object[])null, (string)null, (string)null, false);
		}
	}
}
