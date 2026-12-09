using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace CMS.Plugin.Scripts.Models;

public class SuggestItem
{
	public string? DisplayText { get; set; }

	public IList<string>? Tags { get; set; }

	public string? Descripts { get; set; }

	public ImmutableArray<TaggedText> TaggedTexts { get; set; }
}
