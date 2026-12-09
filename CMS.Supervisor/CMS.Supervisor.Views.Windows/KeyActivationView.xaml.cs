using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using TextBox = System.Windows.Controls.TextBox;

namespace CMS.Supervisor.Views.Windows;

public partial class KeyActivationView : Window
{
	public string? Secret { get; set; }

	public bool LengthFail { get; set; } = true;

	public KeyActivationView()
	{
		InitializeComponent();
		DataObject.AddPastingHandler((DependencyObject)(object)Key1, OnPaste);
	}

	private void OnPaste(object sender, DataObjectPastingEventArgs e)
	{
		string text = Clipboard.GetText();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (text.Length == 19)
		{
			string[] array = text.Split('-');
			if (array.Length >= 4)
			{
				((TextBox)(object)Key1).Text = array[0];
				((TextBox)(object)Key2).Text = array[1];
				((TextBox)(object)Key3).Text = array[2];
				((TextBox)(object)Key4).Text = array[3];
				e.Handled = true;
			}
		}
		if (text.Length == 16)
		{
			((TextBox)(object)Key1).Text = text.Substring(0, 4);
			((TextBox)(object)Key2).Text = text.Substring(4, 4);
			((TextBox)(object)Key3).Text = text.Substring(8, 4);
			((TextBox)(object)Key4).Text = text.Substring(12, 4);
			e.Handled = true;
		}
	}

	private void Active(object sender, RoutedEventArgs e)
	{
		Secret = $"{((TextBox)(object)Key1).Text}-{((TextBox)(object)Key2).Text}-{((TextBox)(object)Key3).Text}-{((TextBox)(object)Key4).Text}";
		if (Secret != null && Secret.Length == 19)
		{
			LengthFail = false;
		}
		DialogResult = true;
		Close();
	}

	private void Cancel(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Key1_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (((TextBox)(object)Key1).Text.Length >= 4)
		{
			((UIElement)(object)Key2).Focus();
		}
	}

	private void Key2_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (((TextBox)(object)Key2).Text.Length >= 4)
		{
			((UIElement)(object)Key3).Focus();
		}
		else if (((TextBox)(object)Key2).Text.Length == 0)
		{
			((UIElement)(object)Key1).Focus();
			((TextBox)(object)Key1).CaretIndex = ((TextBox)(object)Key1).MaxLength;
		}
	}

	private void Key3_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (((TextBox)(object)Key3).Text.Length >= 4)
		{
			((UIElement)(object)Key4).Focus();
		}
		else if (((TextBox)(object)Key3).Text.Length == 0)
		{
			((UIElement)(object)Key2).Focus();
			((TextBox)(object)Key2).CaretIndex = ((TextBox)(object)Key2).MaxLength;
		}
	}

	private void Key4_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (((TextBox)(object)Key4).Text.Length == 0)
		{
			((UIElement)(object)Key3).Focus();
			((TextBox)(object)Key3).CaretIndex = ((TextBox)(object)Key3).MaxLength;
		}
	}
}
