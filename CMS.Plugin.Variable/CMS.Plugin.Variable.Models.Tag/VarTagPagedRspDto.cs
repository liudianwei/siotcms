namespace CMS.Plugin.Variable.Models.Tag;

/// <summary>
/// 变量分页返回DTO
/// </summary>
public class VarTagPagedRspDto
{
	public int Page { get; set; }

	public int PageSize { get; set; }

	public VarTagRspDto[] Data { get; set; }

	public int Total { get; set; }

	public int TotalPage { get; set; }
}
