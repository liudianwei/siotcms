namespace CMS.Unit.Alarm.DTO;

public class DragAndMoveRequest<T> where T : class, ISorted
{
	/// <summary>
	/// 目标位置上一个Item的序号
	/// </summary>
	public int DestinationHigherSort { get; set; }

	public T DragItem { get; set; }
}
