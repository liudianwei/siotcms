using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using CMS.Supervisor.ViewModels.OnlineUpdate;
using Microsoft.Extensions.Logging;
using TheArtOfDev.HtmlRenderer.WPF;

namespace CMS.Supervisor.Views.OnlineUpdate;

public partial class UpdateWindow : Window
{
	private ILogger _logger;

	public UpdateWindowViewModel ViewModel { get; }

	public UpdateWindow(UpdateWindowViewModel viewModel, ILogger<UpdateWindow> logger)
	{
		ViewModel = viewModel;
		_logger = logger;
		ViewModel.CurrentWindow = this;
		DataContext = this;
		InitializeComponent();
		viewModel.StartProcess += ViewModel_StartProcess;
		ViewModel.ContentChanged += ViewModel_ContentChanged;
		Task.Run(async () =>
		{
			await ViewModel.InitInfo();
		});
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		MemoryStream streamSource = new MemoryStream(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "update.png")));
		bitmapImage.StreamSource = streamSource;
		bitmapImage.EndInit();
		border.Background = new ImageBrush(bitmapImage);
	}

	private void ViewModel_ContentChanged(object? sender, string e)
	{
		_logger.LogInformation("222UpdateContent信息:" + e);
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			((HtmlControl)Wb).Text = "\r\n<html>\r\n    <head>\r\n        <header><style>*{color: white;}</style></header>\r\n    </head>\r\n    <body style=\"margin: 0;\">\r\n" + e + "\r\n    </body>\r\n</html>\r\n";
		}));
	}

	private static string ConvertExtendedASCII(string HTML)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in HTML)
		{
			if (c > '\u007f')
			{
				stringBuilder.Append("&#" + Convert.ToInt32(c) + ";");
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private void ViewModel_StartProcess(object? sender, EventArgs e)
	{
		Close();
	}

	private void StackPanel_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}
}
