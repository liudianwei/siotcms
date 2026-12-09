namespace CMS.Framework.Models.Interfaces;

public interface IPrimaryKey<T>
{
	T Id { get; set; }
}
