using Microsoft.IO;

namespace CMS.Unit.Data.Abstractions.DataSetProviders.Models;

internal class SharedMemoryStream
{
	public static readonly RecyclableMemoryStreamManager StreamManager = new RecyclableMemoryStreamManager();
}
