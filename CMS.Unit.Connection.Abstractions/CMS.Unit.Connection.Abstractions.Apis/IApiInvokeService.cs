using System;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.Executions;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface IApiInvokeService
{
	Task<ClientModeAPIHandleResult> InvokeAsync(ApiServiceConfigDto serviceCfg, ApiConfigDto apiCfg, ApiParametersAllDto paramCfgs, bool isDebug = false, IParameterValueResolver? parameterValueResolver = null);

	Task<ClientModeAPIHandleResult> InvokeAsync(Guid apiId, IParameterValueResolver? parameterValueResolver = null);
}
