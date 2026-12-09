using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using CMS.Supervisor.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace CMS.Supervisor.ViewModels;

public class ProjectInfoWrapper : ObservableObject
{
	[ObservableProperty]
	private bool isSelected;

	[ObservableProperty]
	private bool isActionSelected;

	public ProjectInfo Info { get; }

	public Visibility IsCurrentVisibility { get; }

	public string ProjectUsed { get; }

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
				OnIsSelectedChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSelected);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsActionSelected
	{
		get
		{
			return isActionSelected;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isActionSelected, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsActionSelected);
				isActionSelected = value;
				OnIsActionSelectedChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsActionSelected);
			}
		}
	}

	public event EventHandler<bool>? IsSelectedChanged;

	public event EventHandler<bool>? IsActionSelectedChanged;

	public ProjectInfoWrapper(ProjectInfo info, string projectUsed)
	{
		Info = info;
		IsCurrentVisibility = ((!info.IsCurrent) ? Visibility.Collapsed : Visibility.Visible);
		ProjectUsed = projectUsed;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnIsSelectedChanged(bool value)
	{
		IsSelectedChanged?.Invoke(this, value);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnIsActionSelectedChanged(bool value)
	{
		IsActionSelectedChanged?.Invoke(this, value);
	}
}
