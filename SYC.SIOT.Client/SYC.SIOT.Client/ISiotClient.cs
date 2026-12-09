namespace SYC.SIOT.Client;

public interface ISiotClient : ISiotConfigClient, ISiotReadWriteClient, ISiotControlClient, ISiotDebugClient
{
}
