using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MiniExcelLibs;

namespace CMS.Framework.DataPipline;

public class ProcessingMethodDescriptionService
{
	private readonly Lazy<List<MethodDescription>> _lazyData;

	public List<MethodDescription> MethodDescriptions => _lazyData.Value;

	public ProcessingMethodDescriptionService()
	{
		_lazyData = new Lazy<List<MethodDescription>>(() =>
		{
			using MemoryStream memoryStream = new MemoryStream();
			File.OpenRead(Path.Combine(AppContext.BaseDirectory, "DataProcessingUnitImpl", "ProcessingMethods", "公式编辑器函数清单.xlsx")).CopyTo(memoryStream);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			List<MethodDescription> list = (from p in memoryStream.Query<MethodDescription>()
				where p.IsDisable == "FALSE"
				select p).ToList();
			list.ForEach((MethodDescription p) =>
			{
				p.IncompatibleTags = ((p.IncompatibleTagsString == null) ? new List<string>() : p.IncompatibleTagsString.Split('\n').ToList());
			});
			return list;
		}, isThreadSafe: true);
	}
}
