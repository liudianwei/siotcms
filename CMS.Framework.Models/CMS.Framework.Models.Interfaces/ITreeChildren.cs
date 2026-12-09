using System.Collections.Generic;

namespace CMS.Framework.Models.Interfaces;

public interface ITreeChildren<T>
{
	IList<T> Children { get; }
}
