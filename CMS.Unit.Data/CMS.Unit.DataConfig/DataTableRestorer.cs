using System.Threading.Tasks;
using CMS.Unit.DataConfig.Abstractions;

namespace CMS.Unit.DataConfig;

public class DataTableRestorer : IDataTableRestorer
{
	private readonly IFilingTableService _filingTableService;

	private readonly IAggregateTableService _aggregateTableService;

	public DataTableRestorer(IFilingTableService filingTableService, IAggregateTableService aggregateTableService)
	{
		_filingTableService = filingTableService;
		_aggregateTableService = aggregateTableService;
	}

	public async Task RestoreAsync()
	{
		await _filingTableService.InitSeedFilingTableStruct();
		await _filingTableService.InitFilingTableStruct();
		await _aggregateTableService.InitAggregateTableStruct();
	}
}
