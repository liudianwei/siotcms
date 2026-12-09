using System;
using System.Threading.Tasks;
using CMS.DataPersistence.Data;

namespace CMS.Unit.DataConfig.Jobs;

public class BackupJob
{
	public const string InputKey = "backup.input";

	private readonly DataOperatorHelper _dataOperatorHelper;

	public IDataSourceProvider DataSourceProvider { get; }

	public BackupInput? Input { get; set; }

	public BackupJob(IDataSourceProvider dataSourceProvider, DataOperatorHelper dataOperatorHelper)
	{
		DataSourceProvider = dataSourceProvider;
		_dataOperatorHelper = dataOperatorHelper;
	}

	public async Task Execute()
	{
		try
		{
			await _dataOperatorHelper.BackupAsync(DataSourceProvider, Input);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
		}
	}
}
