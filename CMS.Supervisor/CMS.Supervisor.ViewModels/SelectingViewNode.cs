using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using CMS.Supervisor.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace CMS.Supervisor.ViewModels;

public class SelectingViewNode : ObservableObject
{
	[ObservableProperty]
	private bool isSelected;

	public ViewNode ViewNode { get; }

	public ObservableCollection<SelectingViewNode> ResultNodes { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsSelected
	{
		get
		{
			return isSelected;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isSelected, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSelected);
				isSelected = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSelected);
			}
		}
	}

	public SelectingViewNode(ViewNode viewNode, ObservableCollection<SelectingViewNode> resultNodes)
	{
		ViewNode = viewNode;
		ResultNodes = resultNodes;
	}
}
