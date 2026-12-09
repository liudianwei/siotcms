using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CMS.Supervisor.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace CMS.Supervisor.ViewModels;

public class ViewSelectViewModel : ObservableObject
{
	[ObservableProperty]
	private string? text;

	public ViewNode? SelectedNode { get; set; }

	public ObservableCollection<ViewNode> Nodes { get; }

	public ObservableCollection<SelectingViewNode> ResultsNodes { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? Text
	{
		get
		{
			return text;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(text, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Text);
				text = value;
				OnTextChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Text);
			}
		}
	}

	public ViewSelectViewModel(ObservableCollection<ViewNode> nodes, ViewNode? selectedNode)
	{
		ResultsNodes = new ObservableCollection<SelectingViewNode>();
		Nodes = nodes;
		SelectedNode = selectedNode;
		Init(null);
	}

	public SelectingViewNode? GetSelectedViewNode()
	{
		return ResultsNodes.FirstOrDefault((SelectingViewNode x) => x.IsSelected);
	}

	private void Init(string? value)
	{
		ResultsNodes.Clear();
		if (string.IsNullOrEmpty(value))
		{
			foreach (ViewNode node in Nodes)
			{
				SelectingViewNode selectingViewNode = new SelectingViewNode(node, ResultsNodes);
				if (selectingViewNode.ViewNode == SelectedNode)
				{
					selectingViewNode.IsSelected = true;
				}
				ResultsNodes.Add(selectingViewNode);
			}
			return;
		}
		foreach (ViewNode node2 in Nodes)
		{
			if (node2.Name != null && node2.Name.Contains(value, StringComparison.OrdinalIgnoreCase))
			{
				SelectingViewNode selectingViewNode2 = new SelectingViewNode(node2, ResultsNodes);
				if (selectingViewNode2.ViewNode == SelectedNode)
				{
					selectingViewNode2.IsSelected = true;
				}
				ResultsNodes.Add(selectingViewNode2);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnTextChanged(string? value)
	{
		Init(value);
	}
}
