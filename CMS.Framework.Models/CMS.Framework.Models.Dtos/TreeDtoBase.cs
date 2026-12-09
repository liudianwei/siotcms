using System.Collections.Generic;
using CMS.Framework.Models.Interfaces;

namespace CMS.Framework.Models.Dtos;

public abstract class TreeDtoBase<T, TKey> : ITreeEntity<T, TKey>, ITreeChildren<T>
{
	public TKey Id { get; set; }

	public TKey? ParentId { get; set; }

	public IList<T> Children { get; set; } = new List<T>();
}
