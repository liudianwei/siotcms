namespace CMS.Framework.DataPipline;

public interface IPublicationClient
{
	string PublisherName { get; }

	void Publish(DataPipelineEvent @event);
}
