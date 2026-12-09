using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CMS.Supervisor;

public class TouchHelper : DependencyObject
{
	internal class MouseCapture
	{
		public double VerticalOffset { get; set; }

		public Point Point
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}
	}

	public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(TouchHelper), (PropertyMetadata)(object)new UIPropertyMetadata(false, IsEnabledChanged));

	private static Dictionary<object, MouseCapture> _captures = new Dictionary<object, MouseCapture>();

	public bool IsEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsEnabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsEnabledProperty, (object)value);
		}
	}

	public static bool GetTouchEnable(DependencyObject obj)
	{
		return (bool)obj.GetValue(IsEnabledProperty);
	}

	public static void SetTouchEnable(DependencyObject obj, bool value)
	{
		obj.SetValue(IsEnabledProperty, (object)value);
	}

	private static void IsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ScrollViewer target)
		{
			if ((bool)e.NewValue)
			{
				target_Loaded(target);
			}
			else
			{
				target_Unloaded(target);
			}
		}
	}

	private static void target_Unloaded(ScrollViewer target)
	{
		_captures.Remove(target);
		target.PreviewMouseLeftButtonDown -= target_PreviewMouseLeftButtonDown;
		target.PreviewMouseMove -= target_PreviewMouseMove;
		target.PreviewMouseLeftButtonUp -= target_PreviewMouseLeftButtonUp;
	}

	private static void target_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (sender is ScrollViewer scrollViewer)
		{
			_captures[sender] = new MouseCapture
			{
				VerticalOffset = scrollViewer.VerticalOffset,
				Point = e.GetPosition(scrollViewer)
			};
		}
	}

	private static void target_Loaded(ScrollViewer target)
	{
		target.PreviewMouseLeftButtonDown += target_PreviewMouseLeftButtonDown;
		target.PreviewMouseMove += target_PreviewMouseMove;
		target.PreviewMouseLeftButtonUp += target_PreviewMouseLeftButtonUp;
	}

	private static void target_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			scrollViewer.ReleaseMouseCapture();
		}
	}

	private static void target_PreviewMouseMove(object sender, MouseEventArgs e)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (!_captures.ContainsKey(sender))
		{
			return;
		}
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			_captures.Remove(sender);
		}
		else if (sender is ScrollViewer scrollViewer)
		{
			MouseCapture mouseCapture = _captures[sender];
			Point position = e.GetPosition(scrollViewer);
			double y = position.Y;
			Point point = mouseCapture.Point;
			double num = y - point.Y;
			if (Math.Abs(num) > 5.0)
			{
				scrollViewer.CaptureMouse();
			}
			scrollViewer.ScrollToVerticalOffset(mouseCapture.VerticalOffset - num);
		}
	}

	static TouchHelper()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
	}
}
