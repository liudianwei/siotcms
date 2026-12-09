using System.Collections.Generic;

namespace CMS.Unit.Trend.Abstractions;

public class CurveGroupCompleteDto
{
	public int CurveGroupId { get; set; }

	public CurveGroupCreateDto? CurveGroupToSave { get; set; }

	public CurveGroupUpdateDto? CurveGroupToUpdate { get; set; }

	public List<CurveBusinessLabelCreateDto>? CurveBusinessLabelToSave { get; set; }

	public List<CurveBusinessLabelUpdateDto>? CurveBusinessLabelToUpdate { get; set; }

	public List<int>? CurveBusinessLabelToDelete { get; set; }

	public CurveGroupCompleteDto()
		: this(init: false)
	{
	}

	public CurveGroupCompleteDto(bool init)
	{
		if (init)
		{
			CurveBusinessLabelToSave = new List<CurveBusinessLabelCreateDto>();
			CurveBusinessLabelToUpdate = new List<CurveBusinessLabelUpdateDto>();
			CurveBusinessLabelToDelete = new List<int>();
		}
	}
}
