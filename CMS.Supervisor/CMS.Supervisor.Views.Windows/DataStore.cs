using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace CMS.Supervisor.Views.Windows;

public class DataStore : ObservableObject
{
	[ObservableProperty]
	private bool isSelected;

	public string Id { get; }

	public string Name { get; }

	public DataTypes Types { get; set; }

	public List<DataStore> Children { get; set; }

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

	public DataStore(string id, string name)
	{
		Id = id;
		Name = name;
		Children = new List<DataStore>();
	}

	public IEnumerable<DataStore> GetSelected()
	{
		if (IsSelected)
		{
			yield return this;
		}
		if (Children == null)
		{
			yield break;
		}
		foreach (DataStore item in Children.SelectMany((DataStore x) => x.GetSelected()))
		{
			yield return item;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnIsSelectedChanged(bool value)
	{
		if (Children == null)
		{
			return;
		}
		foreach (DataStore child in Children)
		{
			child.IsSelected = value;
		}
	}
}
