using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Threading;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Grpc.Core;

namespace SIOT.API;

public static class SIOTInterface
{
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static class __Helper_MessageCache<T>
	{
		public static readonly bool IsBufferMessage = typeof(IBufferMessage).GetTypeInfo().IsAssignableFrom(typeof(T));
	}

	/// <summary>Client for SIOTInterface</summary>
	public class SIOTInterfaceClient : ClientBase<SIOTInterfaceClient>
	{
		/// <summary>Creates a new client for SIOTInterface</summary>
		/// <param name="channel">The channel to use to make remote calls.</param>
		[GeneratedCode("grpc_csharp_plugin", null)]
		public SIOTInterfaceClient(ChannelBase channel)
			: base(channel)
		{
		}

		/// <summary>Creates a new client for SIOTInterface that uses a custom <c>CallInvoker</c>.</summary>
		/// <param name="callInvoker">The callInvoker to use to make remote calls.</param>
		[GeneratedCode("grpc_csharp_plugin", null)]
		public SIOTInterfaceClient(CallInvoker callInvoker)
			: base(callInvoker)
		{
		}

		/// <summary>Protected parameterless constructor to allow creation of test doubles.</summary>
		[GeneratedCode("grpc_csharp_plugin", null)]
		protected SIOTInterfaceClient()
		{
		}

		/// <summary>Protected constructor to allow creation of configured clients.</summary>
		/// <param name="configuration">The client configuration.</param>
		[GeneratedCode("grpc_csharp_plugin", null)]
		protected SIOTInterfaceClient(ClientBaseConfiguration configuration)
			: base(configuration)
		{
		}

		/// <summary>
		///             变量实时读取(redis缓存)
		/// </summary>
		/// <param name="headers">The initial metadata to send with the call. This parameter is optional.</param>
		/// <param name="deadline">An optional deadline for the call. The call will be cancelled if deadline is hit.</param>
		/// <param name="cancellationToken">An optional token for canceling the call.</param>
		/// <returns>The call object.</returns>
		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncDuplexStreamingCall<SIOTReadRequest, SIOTReadResponse> Read(Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return Read(new CallOptions(headers, deadline, cancellationToken));
		}

		/// <summary>
		///             变量实时读取(redis缓存)
		/// </summary>
		/// <param name="options">The options for the call.</param>
		/// <returns>The call object.</returns>
		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncDuplexStreamingCall<SIOTReadRequest, SIOTReadResponse> Read(CallOptions options)
		{
			return CallInvoker.AsyncDuplexStreamingCall(__Method_Read, null, options);
		}

		/// <summary>
		///             变量实时读取(读PLC)
		/// </summary>
		/// <param name="headers">The initial metadata to send with the call. This parameter is optional.</param>
		/// <param name="deadline">An optional deadline for the call. The call will be cancelled if deadline is hit.</param>
		/// <param name="cancellationToken">An optional token for canceling the call.</param>
		/// <returns>The call object.</returns>
		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncDuplexStreamingCall<SIOTReadextRequest, SIOTReadextResponse> Readext(Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return Readext(new CallOptions(headers, deadline, cancellationToken));
		}

		/// <summary>
		///             变量实时读取(读PLC)
		/// </summary>
		/// <param name="options">The options for the call.</param>
		/// <returns>The call object.</returns>
		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncDuplexStreamingCall<SIOTReadextRequest, SIOTReadextResponse> Readext(CallOptions options)
		{
			return CallInvoker.AsyncDuplexStreamingCall(__Method_Readext, null, options);
		}

		/// <summary>
		///             变量实时下发
		/// </summary>
		/// <param name="headers">The initial metadata to send with the call. This parameter is optional.</param>
		/// <param name="deadline">An optional deadline for the call. The call will be cancelled if deadline is hit.</param>
		/// <param name="cancellationToken">An optional token for canceling the call.</param>
		/// <returns>The call object.</returns>
		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncDuplexStreamingCall<SIOTWriteRequest, SIOTWriteResponse> Write(Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return Write(new CallOptions(headers, deadline, cancellationToken));
		}

		/// <summary>
		///             变量实时下发
		/// </summary>
		/// <param name="options">The options for the call.</param>
		/// <returns>The call object.</returns>
		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncDuplexStreamingCall<SIOTWriteRequest, SIOTWriteResponse> Write(CallOptions options)
		{
			return CallInvoker.AsyncDuplexStreamingCall(__Method_Write, null, options);
		}

		/// <summary>Creates a new instance of client from given <c>ClientBaseConfiguration</c>.</summary>
		[GeneratedCode("grpc_csharp_plugin", null)]
		protected override SIOTInterfaceClient NewInstance(ClientBaseConfiguration configuration)
		{
			return new SIOTInterfaceClient(configuration);
		}
	}

	private static readonly string __ServiceName = "SIOT.API.SIOTInterface";

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<SIOTReadRequest> __Marshaller_SIOT_API_SIOTReadRequest = Marshallers.Create(__Helper_SerializeMessage, (DeserializationContext context) => __Helper_DeserializeMessage(context, SIOTReadRequest.Parser));

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<SIOTReadResponse> __Marshaller_SIOT_API_SIOTReadResponse = Marshallers.Create(__Helper_SerializeMessage, (DeserializationContext context) => __Helper_DeserializeMessage(context, SIOTReadResponse.Parser));

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<SIOTReadextRequest> __Marshaller_SIOT_API_SIOTReadextRequest = Marshallers.Create(__Helper_SerializeMessage, (DeserializationContext context) => __Helper_DeserializeMessage(context, SIOTReadextRequest.Parser));

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<SIOTReadextResponse> __Marshaller_SIOT_API_SIOTReadextResponse = Marshallers.Create(__Helper_SerializeMessage, (DeserializationContext context) => __Helper_DeserializeMessage(context, SIOTReadextResponse.Parser));

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<SIOTWriteRequest> __Marshaller_SIOT_API_SIOTWriteRequest = Marshallers.Create(__Helper_SerializeMessage, (DeserializationContext context) => __Helper_DeserializeMessage(context, SIOTWriteRequest.Parser));

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<SIOTWriteResponse> __Marshaller_SIOT_API_SIOTWriteResponse = Marshallers.Create(__Helper_SerializeMessage, (DeserializationContext context) => __Helper_DeserializeMessage(context, SIOTWriteResponse.Parser));

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<SIOTReadRequest, SIOTReadResponse> __Method_Read = new Method<SIOTReadRequest, SIOTReadResponse>(MethodType.DuplexStreaming, __ServiceName, "Read", __Marshaller_SIOT_API_SIOTReadRequest, __Marshaller_SIOT_API_SIOTReadResponse);

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<SIOTReadextRequest, SIOTReadextResponse> __Method_Readext = new Method<SIOTReadextRequest, SIOTReadextResponse>(MethodType.DuplexStreaming, __ServiceName, "Readext", __Marshaller_SIOT_API_SIOTReadextRequest, __Marshaller_SIOT_API_SIOTReadextResponse);

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<SIOTWriteRequest, SIOTWriteResponse> __Method_Write = new Method<SIOTWriteRequest, SIOTWriteResponse>(MethodType.DuplexStreaming, __ServiceName, "Write", __Marshaller_SIOT_API_SIOTWriteRequest, __Marshaller_SIOT_API_SIOTWriteResponse);

	/// <summary>Service descriptor</summary>
	public static ServiceDescriptor Descriptor => SiotInterfaceReflection.Descriptor.Services[0];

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
}
