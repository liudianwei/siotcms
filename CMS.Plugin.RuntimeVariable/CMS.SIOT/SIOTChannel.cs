using System.CodeDom.Compiler;
using System.Reflection;
using System.Threading.Tasks;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Grpc.Core;

namespace CMS.SIOT;

public static class SIOTChannel
{
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static class __Helper_MessageCache<T>
	{
		public static readonly bool IsBufferMessage = typeof(IBufferMessage).GetTypeInfo().IsAssignableFrom(typeof(T));
	}

	/// <summary>Base class for server-side implementations of SIOTChannel</summary>
	[BindServiceMethod(typeof(SIOTChannel), "BindService")]
	public abstract class SIOTChannelBase
	{
		/// <summary>
		///             push change var
		/// </summary>
		/// <param name="requestStream">Used for reading requests from the client.</param>
		/// <param name="responseStream">Used for sending responses back to the client.</param>
		/// <param name="context">The context of the server-side call handler being invoked.</param>
		/// <returns>A task indicating completion of the handler.</returns>
		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Task Changed(IAsyncStreamReader<SIOTChangeRequest> requestStream, IServerStreamWriter<SIOTChannelResponse> responseStream, ServerCallContext context)
		{
			throw new RpcException(new Status(StatusCode.Unimplemented, ""));
		}
	}

	private static readonly string __ServiceName = "CMS.SIOT.SIOTChannel";

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<SIOTChangeRequest> __Marshaller_CMS_SIOT_SIOTChangeRequest = Marshallers.Create(__Helper_SerializeMessage, (DeserializationContext context) => __Helper_DeserializeMessage(context, SIOTChangeRequest.Parser));

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<SIOTChannelResponse> __Marshaller_CMS_SIOT_SIOTChannelResponse = Marshallers.Create(__Helper_SerializeMessage, (DeserializationContext context) => __Helper_DeserializeMessage(context, SIOTChannelResponse.Parser));

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<SIOTChangeRequest, SIOTChannelResponse> __Method_Changed = new Method<SIOTChangeRequest, SIOTChannelResponse>(MethodType.DuplexStreaming, __ServiceName, "Changed", __Marshaller_CMS_SIOT_SIOTChangeRequest, __Marshaller_CMS_SIOT_SIOTChannelResponse);

	/// <summary>Service descriptor</summary>
	public static ServiceDescriptor Descriptor => SiotChannelReflection.Descriptor.Services[0];

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context)
	{
		if (message is IBufferMessage)
		{
			context.SetPayloadLength(message.CalculateSize());
			message.WriteTo(context.GetBufferWriter());
			context.Complete();
		}
		else
		{
			context.Complete(message.ToByteArray());
		}
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage<T>(DeserializationContext context, MessageParser<T> parser) where T : IMessage<T>
	{
		if (__Helper_MessageCache<T>.IsBufferMessage)
		{
			return parser.ParseFrom(context.PayloadAsReadOnlySequence());
		}
		return parser.ParseFrom(context.PayloadAsNewBuffer());
	}

	/// <summary>Creates service definition that can be registered with a server</summary>
	/// <param name="serviceImpl">An object implementing the server-side handling logic.</param>
	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(SIOTChannelBase serviceImpl)
	{
		return ServerServiceDefinition.CreateBuilder().AddMethod(__Method_Changed, serviceImpl.Changed).Build();
	}

	/// <summary>Register service method with a service binder with or without implementation. Useful when customizing the service binding logic.
	/// Note: this method is part of an experimental API that can change or be removed without any prior notice.</summary>
	/// <param name="serviceBinder">Service methods will be bound by calling <c>AddMethod</c> on this object.</param>
	/// <param name="serviceImpl">An object implementing the server-side handling logic.</param>
	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, SIOTChannelBase serviceImpl)
	{
		serviceBinder.AddMethod(__Method_Changed, (serviceImpl == null) ? null : new DuplexStreamingServerMethod<SIOTChangeRequest, SIOTChannelResponse>(serviceImpl.Changed));
	}
}
