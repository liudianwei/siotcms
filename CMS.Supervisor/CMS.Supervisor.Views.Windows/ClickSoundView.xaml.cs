using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Markup;

namespace CMS.Supervisor.Views.Windows;

public partial class ClickSoundView : Window
{
	private class ClickSoundValue
	{
		public string FileName { get; set; }

		public string ActualFileName { get; set; }

		public string Value { get; set; }

		public ClickSoundValue()
		{
		}

		public ClickSoundValue(string fileName, string value)
		{
			FileName = fileName;
			Value = value;
			ActualFileName = Path.GetFileNameWithoutExtension(fileName) + ".wav";
		}
	}

	private static readonly List<ClickSoundValue> values = new List<ClickSoundValue>
	{
		new ClickSoundValue("audio1.mp3", "提示音1"),
		new ClickSoundValue("audio2.mp3", "提示音2"),
		new ClickSoundValue("audio3.mp3", "提示音3"),
		new ClickSoundValue("audio4.mp3", "提示音4"),
		new ClickSoundValue("audio5.mp3", "提示音5")
	};

	public bool IsEnableClickSound { get; set; }

	public string Value { get; set; }

	public ClickSoundView(bool isEnable, string selectedValue)
	{
		InitializeComponent();
		IsEnableClickSound = isEnable;
		Value = selectedValue;
		IsEnableCheck.IsChecked = isEnable;
		int num = values.FindIndex((ClickSoundValue x) => x.FileName == selectedValue);
		Cbx.SelectedIndex = ((num != -1) ? num : 0);
		Cbx.ItemsSource = values;
	}

	private void Save(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Value = ((ClickSoundValue)Cbx.SelectedItem).FileName;
		Close();
	}

	private void Cancel(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Test(object sender, RoutedEventArgs e)
	{
		string actualFileName = ((ClickSoundValue)Cbx.SelectedItem).ActualFileName;
		using Stream stream = Application.GetResourceStream(new Uri("/Resources/Audio/" + actualFileName, UriKind.Relative)).Stream;
		new SoundPlayer(stream).Play();
	}

	private void CheckBox_Checked(object sender, RoutedEventArgs e)
	{
		IsEnableClickSound = true;
	}

	private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
	{
		IsEnableClickSound = false;
	}
}
