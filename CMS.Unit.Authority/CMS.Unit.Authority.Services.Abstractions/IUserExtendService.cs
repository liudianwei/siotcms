using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Models.ObjectExtending;

namespace CMS.Unit.Authority.Services.Abstractions;

public interface IUserExtendService
{
	Task ValidateAsync(CMSExtraPropertyValidationContext<Guid?> context);

	Task ProcessWhenQueryAsync(IEnumerable<IHasCMSExtraProperties> data);
}
