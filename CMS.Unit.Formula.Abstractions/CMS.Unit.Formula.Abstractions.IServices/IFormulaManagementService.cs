using System;
using System.Threading.Tasks;

namespace CMS.Unit.Formula.Abstractions.IServices;

public interface IFormulaManagementService
{
	Task Upgrade(IServiceProvider serviceProvider);

	Task InitClientService(IServiceProvider serviceProvider);

	Task SetInitCurrentEditFormula(IServiceProvider serviceProvider);

	Task RegisterHandlers(IServiceProvider serviceProvider);

	Task UnRegisterHandlers(IServiceProvider serviceProvider);
}
