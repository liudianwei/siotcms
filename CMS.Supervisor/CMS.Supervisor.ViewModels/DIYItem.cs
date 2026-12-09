using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using CMS.Supervisor.Services;
using CMS.Supervisor.Views.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;

namespace CMS.Supervisor.ViewModels;

public class DIYItem : ObservableObject
{
	[ObservableProperty]
	private bool comboxOpen;

	[ObservableProperty]
	private string? displayView;

	[ObservableProperty]
	private ContentTypeSelectItem? selectedContentType;

	[ObservableProperty]
	private ViewItem? selectedView;

	[ObservableProperty]
	private ViewNode? node;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? deleteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? selectCommand;

	public int PageId
	{
		get
		{
			ViewNode? val = Node;
			if (val == null)
			{
				return 0;
			}
			return val.Id;
		}
	}

	public ObservableCollection<ContentTypeSelectItem> ContentTypeSelects { get; }

	public ObservableCollection<ViewItem> Views { get; }

	public ObservableCollection<ViewItem> SelectViews { get; }

	public ObservableCollection<ViewNode> ViewNodes { get; }

	public ObservableCollection<DIYItem> DIYItems { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ComboxOpen
	{
		get
		{
			return comboxOpen;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(comboxOpen, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ComboxOpen);
				comboxOpen = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ComboxOpen);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? DisplayView
	{
		get
		{
			return displayView;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(displayView, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DisplayView);
				displayView = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DisplayView);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ContentTypeSelectItem? SelectedContentType
	{
		get
		{
			return selectedContentType;
		}
		set
		{
			if (!EqualityComparer<ContentTypeSelectItem>.Default.Equals(selectedContentType, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedContentType);
				selectedContentType = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedContentType);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ViewItem? SelectedView
	{
		get
		{
			return selectedView;
		}
		set
		{
			if (!EqualityComparer<ViewItem>.Default.Equals(selectedView, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedView);
				selectedView = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedView);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ViewNode? Node
	{
		get
		{
			return node;
		}
		set
		{
			if (!EqualityComparer<ViewNode>.Default.Equals(node, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Node);
				node = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Node);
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
	public IRelayCommand SelectCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = selectCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Select);
				RelayCommand val2 = val;
				selectCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public DIYItem(ObservableCollection<ContentTypeSelectItem> contentTypeSelects, ObservableCollection<ViewItem> views, ObservableCollection<ViewNode> viewNodes, ObservableCollection<DIYItem> dIYItems)
	{
		ContentTypeSelects = contentTypeSelects;
		SelectedContentType = contentTypeSelects.FirstOrDefault();
		Views = new ObservableCollection<ViewItem>();
		foreach (ViewItem view in views)
		{
			ViewItem item = new ViewItem(view, dIYItems)
			{
				DIYItem = this
			};
			Views.Add(item);
		}
		SelectViews = new ObservableCollection<ViewItem>();
		ViewNodes = viewNodes;
		Node = ViewNodes.FirstOrDefault();
		DIYItems = dIYItems;
	}

	[RelayCommand]
	public void Delete()
	{
		DIYItems.Remove(this);
	}

	[RelayCommand]
	public void Select()
	{
		ViewSelectViewModel viewSelectViewModel = new ViewSelectViewModel(ViewNodes, Node);
		ViewSelectView viewSelectView = new ViewSelectView(viewSelectViewModel);
		((Window)(object)viewSelectView).ShowDialog();
		if (viewSelectView.Ok)
		{
			Node = viewSelectViewModel.GetSelectedViewNode()?.ViewNode;
		}
		SelectedView = null;
	}
}
