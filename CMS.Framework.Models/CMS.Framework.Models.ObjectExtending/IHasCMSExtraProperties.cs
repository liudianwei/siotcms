namespace CMS.Framework.Models.ObjectExtending;

public interface IHasCMSExtraProperties
{
	CMSExtraPropertyDictionary? ExtraProperties { get; set; }
}
