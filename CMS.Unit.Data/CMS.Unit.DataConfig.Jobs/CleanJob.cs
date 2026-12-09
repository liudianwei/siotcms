using System.Threading.Tasks;
using CMS.DataPersistence.Data;

namespace CMS.Unit.DataConfig.Jobs;

public class CleanJob
{
	public const string InputKey = "clean.input";

	private readonly DataOperatorHelper _dataOperatorHelper;

	public IDataSourceProvider DataSourceProvider { get; }

	public CleanInput? Input { get; set; }

	public CleanJob(IDataSourceProvider dataSourceProvider, DataOperatorHelper dataOperatorHelper)
	{
		DataSourceProvider = dataSourceProvider;
		_dataOperatorHelper = dataOperatorHelper;
	}

	public Task Execute()
	{
		return _dataOperatorHelper.CleanUpAsync(DataSourceProvider, Input);
	}
}
