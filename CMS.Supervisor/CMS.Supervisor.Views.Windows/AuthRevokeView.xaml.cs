using System;
using System.Windows;
using System.Windows.Markup;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization.Enums;

namespace CMS.Supervisor.Views.Windows;

public partial class AuthRevokeView : Window
{
	public AuthRevokeView(LanguageManager root, AuthorizationType type)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		InitializeComponent();
		switch ((int)type - 1)
		{
		case 0:
			TipRevoke.Text = root.Root["AuthRevoke:Content", Array.Empty<object>()];
			break;
		case 1:
			TipRevoke.Text = root.Root["AuthRevoke:ContentDog", Array.Empty<object>()];
			break;
		case 2:
			TipRevoke.Text = root.Root["AuthRevoke:ContentFile", Array.Empty<object>()];
			break;
		}
	}

	private void Revoke(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void Cancel(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
