using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Unit.Data.Core.Models.Metadata;

internal class JsonFileMetadataInfo : MetadataBasicInfo
{
	public string DirectoryPath { get; set; }

	public string FileName { get; set; }
}
