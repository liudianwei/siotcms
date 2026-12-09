using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Ao.Stock.Querying;
using Ao.Stock.Warehouse;

namespace CMS.Data.Stressing;

internal class DirectDelegateSQLBackup : SQLBackup
{
	public TextWriter Writer { get; }

	public DirectDelegateSQLBackup(IMethodWrapper methodWrapper, string table, TextWriter textWriter, string database = null)
		: base(methodWrapper, table, database)
	{
		Writer = textWriter;
	}

	protected override string Create(IEnumerable<object[]> datas)
	{
		Writer.Write(NamePairs);
		int num = datas.Count();
		foreach (object[] data in datas)
		{
			Writer.Write('(');
			for (int i = 0; i < data.Length; i++)
			{
				if (i != 0)
				{
					Writer.Write(',');
				}
				object input = data[i];
				string text = MethodWrapper.WrapValue(input);
				if (MethodWrapper == DefaultMethodWrapper.MySql)
				{
					text = text.Replace("\\", "\\\\");
				}
				text = text.Replace("\n", "\\n");
				if (text.Length > 2 && text.StartsWith('\'') && text.EndsWith('\''))
				{
					string text2 = text.Substring(1, text.Length - 2);
					text = "'" + text2.Replace("'", "''") + "'";
				}
				Writer.Write(text);
			}
			Writer.Write(')');
			num--;
			if (num > 0)
			{
				Writer.Write(',');
			}
		}
		Writer.WriteLine(';');
		return string.Empty;
	}

	protected override Task WriteAsync(string output)
	{
		return Task.CompletedTask;
	}
}
