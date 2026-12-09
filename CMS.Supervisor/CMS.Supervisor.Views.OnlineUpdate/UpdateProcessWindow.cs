using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Markup;
using System.Windows.Threading;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models.Consts;
using CMS.Supervisor.RemoteServices.Dtos;
using CMS.Supervisor.Services;
using Microsoft.Extensions.Logging;
using Wpf.Ui.Controls;
using Wpf.Ui.Controls.Interfaces;
using Wpf.Ui.Mvvm.Contracts;

using Button = Wpf.Ui.Controls.Button;

namespace CMS.Supervisor.Views.OnlineUpdate;

public partial class UpdateProcessWindow : UiWindow
{
	private readonly struct HttpDownloadInfo(long total, long current)
	{
		public long Total { get; } = total;

		public long Current { get; } = current;

		public double Rate
		{
			get
			{
				if (Total == 0L)
				{
					return 0.0;
				}
				return (double)Current / (double)Total * 100.0;
			}
		}
	}

	private readonly List<OnlineUpdateResDto> updateRes;

	private readonly ILogger logger;

	private string updateTypeStr;

	private string updateInfoPath;

	private IDialogService dialogService;

	private readonly UpdateService _updateService;

	private System.Windows.Forms.NotifyIcon notifyIconService = new System.Windows.Forms.NotifyIcon
	{
		BalloonTipText = LanguageManager.Instance.Root["Updater:Processing:Downing", Array.Empty<object>()]
	};


	public UpdateProcessWindow(List<OnlineUpdateResDto> updateRes, ILogger logger, string updateTypeStr, string updateInfoPath, IDialogService dialogService, UpdateService updateService)
	{
		InitializeComponent();
		this.updateRes = updateRes;
		this.logger = logger;
		this.updateTypeStr = updateTypeStr;
		this.updateInfoPath = updateInfoPath;
		_updateService = updateService;
		Task.Run(async () =>
		{
			await UpdateAsync();
		});
		this.dialogService = dialogService;
	}

	private void DownProgessInfo(double pos)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			Pb.Value = pos;
			TbxProc.Text = string.Format(LanguageManager.Instance.Root["Updater:Processing:Downing2", Array.Empty<object>()] ?? "", $"{pos:0.00}");
		}));
	}

	private void DecompressProgessInfo(double pos)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			Pb.Value = pos;
			TbxProc.Text = string.Format(LanguageManager.Instance.Root["Updater:Processing:Decompressing", Array.Empty<object>()] ?? "", $"{pos:0.00}");
		}));
	}

	private void InstallProgessInfo(double pos)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			Pb.Value = pos;
			TbxProc.Text = string.Format(LanguageManager.Instance.Root["Updater:Processing:Installing", Array.Empty<object>()] ?? "", $"{pos:0.00}");
		}));
	}

	private void SetCancelBtnStatus(bool status)
	{
		((DispatcherObject)this).Dispatcher.Invoke<bool>((Func<bool>)(() =>
		{
			Button cancelBtn = CancelBtn;
			bool flag = (((UIElement)(object)TitleSpan).IsEnabled = status);
			return ((UIElement)(object)cancelBtn).IsEnabled = flag;
		}));
	}

	private async Task UpdateAsync()
	{
		DownProgessInfo(0.0);
		if (string.IsNullOrWhiteSpace(AppConst.OfflineUpdatePackagePath))
		{
			await _updateService.UpdateAsync(updateTypeStr, updateRes, (Action<double>)((double downLoadProgressRate) =>
			{
				DownProgessInfo(downLoadProgressRate);
			}), (Action<double>)((double decompressProcess) =>
			{
				DecompressProgessInfo(decompressProcess);
			}), (Action<double>)((double installProcess) =>
			{
				InstallProgessInfo(installProcess);
			}), (Action<bool>)((bool cancelBtnStatus) =>
			{
				SetCancelBtnStatus(cancelBtnStatus);
			}));
		}
		else
		{
			SetCancelBtnStatus(status: false);
			_updateService.OfficeUpdate((Action<double>)((double decompressionProgress) =>
			{
				DecompressProgessInfo(decompressionProgress);
			}), (Action<double>)((double installProcess) =>
			{
				InstallProgessInfo(installProcess);
			}));
			SetCancelBtnStatus(status: true);
		}
	}

	private async void Button_Click(object sender, RoutedEventArgs e)
	{
		await CloseIf();
	}

	private async Task CloseIf()
	{
		Dialog dialog = RootDialog;
		dialog.ButtonLeftName = LanguageManager.Instance.Root["Updater:Processing:ClosePop:Yes", Array.Empty<object>()];
		dialog.ButtonRightName = LanguageManager.Instance.Root["Updater:Processing:ClosePop:No", Array.Empty<object>()];
		dialog.Title = LanguageManager.Instance.Root["Updater:Processing:ClosePop:Cancel", Array.Empty<object>()];
		((ContentControl)(object)dialog).Content = new TextBlock
		{
			Text = LanguageManager.Instance.Root["Updater:Processing:ClosePop:Tips", Array.Empty<object>()],
			Margin = new Thickness(0.0, 20.0, 0.0, 0.0),
			TextAlignment = TextAlignment.Center
		};
		((System.Windows.Controls.Control)(object)dialog).HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center;
		dialogService.SetDialogControl((IDialogControl)(object)dialog);
		try
		{
			if ((int)(await dialog.ShowAndWaitAsync(true)) == 1)
			{
				notifyIconService.Visible = false;
				SwitchProcess();
				notifyIconService.Dispose();
				Environment.Exit(0);
			}
		}
		finally
		{
			dialog.Hide();
		}
	}

	private void SwitchProcess()
	{
		Process.Start(Path.Combine(AppConst.TargetAppPath, "CMS.Supervisor.exe"), "--updatorStart");
		ShareMemory.SetClose(false);
		notifyIconService.Visible = false;
		notifyIconService.Dispose();
		Environment.Exit(0);
	}

	private void Button_Click_1(object sender, RoutedEventArgs e)
	{
		Stream stream = System.Windows.Application.GetResourceStream(new Uri("/Resources/App.ico", UriKind.Relative))?.Stream;
		if (stream != null)
		{
			notifyIconService.Icon = new Icon(stream);
			notifyIconService.Text = LanguageManager.Instance.Root["Updater:Processing:Downing", Array.Empty<object>()];
			notifyIconService.DoubleClick += NotifyIconService_DoubleClick;
			notifyIconService.Visible = true;
			((Window)this).Hide();
		}
	}

	private void NotifyIconService_DoubleClick(object? sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			((Window)this).Show();
		}));
		notifyIconService.Visible = false;
	}

	private async void TitleBarButton_Click(object sender, RoutedEventArgs e)
	{
		await CloseIf();
	}



}
