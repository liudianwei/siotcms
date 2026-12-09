using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;

namespace CMS.Supervisor.ViewModels;

public class ViewItem : ObservableObject
{
	[ObservableProperty]
	private string? viewName;

	[ObservableProperty]
	private int id;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? deleteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand<ViewItem>? selectItemCommand;

	public DIYItem DIYItem { get; set; }

	public ObservableCollection<DIYItem> DIYItems { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? ViewName
	{
		get
		{
			return viewName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(viewName, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ViewName);
				viewName = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ViewName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int Id
	{
		get
		{
			return id;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(id, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Id);
				id = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Id);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand DeleteCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = deleteCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Delete);
				RelayCommand val2 = val;
				deleteCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<ViewItem> SelectItemCommand => (IRelayCommand<ViewItem>)(object)(selectItemCommand ?? (selectItemCommand = new RelayCommand<ViewItem>((Action<ViewItem>)SelectItem)));

	public ViewItem(ViewItem vi, ObservableCollection<DIYItem> diyItem)
	{
		Id = vi.Id;
		ViewName = vi.ViewName;
		DIYItems = diyItem;
	}

	public ViewItem(int id, string? viewName, ObservableCollection<DIYItem> diyItem)
	{
		Id = id;
		ViewName = viewName;
		DIYItems = diyItem;
	}

	[RelayCommand]
	private void Delete()
	{
		DIYItem.SelectViews.Remove(this);
	}

	[RelayCommand]
	public void SelectItem(ViewItem view)
	{
		if (!DIYItem.SelectViews.Contains(view) && DIYItems.All((DIYItem x) => !x.SelectViews.Contains(view)))
		{
			DIYItem.SelectViews.Add(view);
		}
		DIYItem.ComboxOpen = false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ViewItem viewItem)
		{
			return viewItem.Id == Id;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Id;
	}
}
