using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Media;
using CMS.HotPlug.Core;
using CMS.HotPlug.Core.Models;

namespace CMS.Supervisor.Models;

public class RegistryHotPlugInfoExtend : RegistryHotPlugInfo, INotifyPropertyChanged
{
	private bool isChecked;

	private int no;

	private bool? isUpgrade;

	private ImageSource upgradeImage;

	private string? upgradeInfo;

	private List<ServerFileAttributes> upgradFiles = new List<ServerFileAttributes>();

	public bool IsChecked
	{
		get
		{
			return isChecked;
		}
		set
		{
			isChecked = value;
			OnPropertyChanged("IsChecked");
		}
	}

	public string AuthorizationStatus { get; set; } = "未授权";

	public int No
	{
		get
		{
			return no;
		}
		set
		{
			no = value;
			OnPropertyChanged("No");
		}
	}

	public bool? IsUpgrade
	{
		get
		{
			return isUpgrade;
		}
		set
		{
			if (isUpgrade != value)
			{
				isUpgrade = value;
				OnPropertyChanged("IsUpgrade");
			}
		}
	}

	public ImageSource UpgradeImage
	{
		get
		{
			return upgradeImage;
		}
		set
		{
			if (!object.Equals(upgradeImage, value))
			{
				upgradeImage = value;
				OnPropertyChanged("UpgradeImage");
			}
		}
	}

	public string? UpgradeInfo
	{
		get
		{
			return upgradeInfo;
		}
		set
		{
			if (!(upgradeInfo == value))
			{
				upgradeInfo = value;
				OnPropertyChanged("UpgradeInfo");
			}
		}
	}

	public List<ServerFileAttributes> UpgradFiles
	{
		get
		{
			return upgradFiles;
		}
		set
		{
			if (upgradFiles != value)
			{
				upgradFiles = value ?? new List<ServerFileAttributes>();
				OnPropertyChanged("UpgradFiles");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public RegistryHotPlugInfoExtend(RegistryHotPlugInfo hotPlugInfo)
	{
		PropertyInfo[] properties = ((object)hotPlugInfo).GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = propertyInfo.GetValue(hotPlugInfo);
			PropertyInfo property = ((object)this).GetType().GetProperty(propertyInfo.Name, propertyInfo.PropertyType);
			if (property != null && property.CanWrite)
			{
				property.SetValue(this, value);
			}
		}
	}
}
