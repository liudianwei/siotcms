namespace CMS.Framework.Models.Interfaces;

public interface ITreeEntity<T, TKey> : ITreeChildren<T>
{
	TKey Id { get; set; }

	TKey? ParentId { get; set; }
}
