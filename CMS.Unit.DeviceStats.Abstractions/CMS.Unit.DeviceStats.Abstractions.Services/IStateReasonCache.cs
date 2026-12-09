using System;
using System.Collections.Generic;
using CMS.Unit.DeviceStats.Models.Dtos;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IStateReasonCache
{
	IList<StateReasonDto> GetAll();

	bool Exists(Guid typeId, string name);

	void Add(StateReasonDto dto);

	void RemoveMany(IList<Guid> ids);

	void UpdateAll(IList<StateReasonDto> reasons);
}
