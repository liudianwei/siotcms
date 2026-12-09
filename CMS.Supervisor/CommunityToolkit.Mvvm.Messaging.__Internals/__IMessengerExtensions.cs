using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using CMS.Supervisor.Events;
using CMS.Supervisor.ViewModels;

namespace CommunityToolkit.Mvvm.Messaging.__Internals;

[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.IMessengerRegisterAllGenerator", "8.2.0.0")]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("This type is not intended to be used directly by user code")]
[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)]
internal static class __IMessengerExtensions
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This method is not intended to be called directly by user code")]
	public static Action<IMessenger, object> CreateAllMessagesRegistrator(AuthViewModel _)
	{
		return RegisterAll;
		static void RegisterAll(IMessenger messenger, object obj)
		{
			AuthViewModel authViewModel = (AuthViewModel)obj;
			IMessengerExtensions.Register<AuthorizationEvent>(messenger, (IRecipient<AuthorizationEvent>)(object)authViewModel);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This method is not intended to be called directly by user code")]
	public static Action<IMessenger, object, TToken> CreateAllMessagesRegistratorWithToken<TToken>(AuthViewModel _) where TToken : IEquatable<TToken>
	{
		return RegisterAll;
		static void RegisterAll(IMessenger messenger, object obj, TToken token)
		{
			AuthViewModel authViewModel = (AuthViewModel)obj;
			IMessengerExtensions.Register<AuthorizationEvent, TToken>(messenger, (IRecipient<AuthorizationEvent>)(object)authViewModel, token);
		}
	}
}
