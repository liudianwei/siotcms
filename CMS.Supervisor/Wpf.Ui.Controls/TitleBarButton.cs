using System;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpf.Ui.Controls;

internal class TitleBarButton : Button
{
	public static readonly DependencyProperty ButtonTypeProperty = DependencyProperty.Register("ButtonType", typeof(TitleBarButtonType), typeof(TitleBarButton), new PropertyMetadata((object)TitleBarButtonType.Unknown, (PropertyChangedCallback)ButtonTypePropertyCallback));

	public static readonly DependencyProperty ButtonsForegroundProperty = DependencyProperty.Register("ButtonsForeground", typeof(Brush), typeof(TitleBarButton), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits));

	private WM_NCHITTEST _returnValue;

	private Brush _defaultBackgroundBrush = Brushes.Transparent;

	private bool _isClickedDown;

	public TitleBarButtonType ButtonType
	{
		get
		{
			return (TitleBarButtonType)((DependencyObject)this).GetValue(ButtonTypeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ButtonTypeProperty, (object)value);
		}
	}

	public Brush ButtonsForeground
	{
		get
		{
			return (Brush)((DependencyObject)this).GetValue(ButtonsForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ButtonsForegroundProperty, (object)value);
		}
	}

	public bool IsHovered { get; private set; }

	public void Hover()
	{
		if (!IsHovered)
		{
			((Control)this).Background = ((Button)this).MouseOverBackground;
			IsHovered = true;
		}
	}

	public void RemoveHover()
	{
		if (IsHovered)
		{
			((Control)this).Background = _defaultBackgroundBrush;
			IsHovered = false;
			_isClickedDown = false;
		}
	}

	public void InvokeClick()
	{
		if (new ButtonAutomationPeer((Button)(object)this).GetPattern(PatternInterface.Invoke) is IInvokeProvider invokeProvider)
		{
			invokeProvider.Invoke();
		}
		_isClickedDown = false;
	}

	internal bool ReactToHwndHook(WM msg, nint lParam, out nint returnIntPtr)
	{
		returnIntPtr = IntPtr.Zero;
		switch (msg)
		{
		case WM.NCHITTEST:
			if (((UIElement)(object)this).IsMouseOverElement(lParam))
			{
				Hover();
				returnIntPtr = (nint)_returnValue;
				return true;
			}
			RemoveHover();
			return false;
		case WM.NCMOUSELEAVE:
			RemoveHover();
			return false;
		case WM.NCLBUTTONDOWN:
			if (((UIElement)(object)this).IsMouseOverElement(lParam))
			{
				_isClickedDown = true;
				return true;
			}
			break;
		case WM.NCLBUTTONUP:
			if (_isClickedDown && ((UIElement)(object)this).IsMouseOverElement(lParam))
			{
				InvokeClick();
				return true;
			}
			break;
		}
		return false;
	}

	private void UpdateReturnValue(TitleBarButtonType buttonType)
	{
		_returnValue = buttonType switch
		{
			TitleBarButtonType.Unknown => WM_NCHITTEST.HTNOWHERE, 
			TitleBarButtonType.Help => WM_NCHITTEST.HTHELP, 
			TitleBarButtonType.Minimize => WM_NCHITTEST.HTMINBUTTON, 
			TitleBarButtonType.Close => WM_NCHITTEST.HTCLOSE, 
			TitleBarButtonType.Restore => WM_NCHITTEST.HTMAXBUTTON, 
			TitleBarButtonType.Maximize => WM_NCHITTEST.HTMAXBUTTON, 
			_ => throw new ArgumentOutOfRangeException("buttonType", buttonType, null), 
		};
	}

	private static void ButtonTypePropertyCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((TitleBarButton)(object)d).UpdateReturnValue((TitleBarButtonType)e.NewValue);
	}

	static TitleBarButton()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}
