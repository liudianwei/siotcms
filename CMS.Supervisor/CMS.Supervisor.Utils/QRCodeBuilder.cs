using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using QRCoder;
using ECCLevel = QRCoder.QRCodeGenerator.ECCLevel;
using EciMode = QRCoder.QRCodeGenerator.EciMode;

namespace CMS.Supervisor.Utils;

public class QRCodeBuilder
{
	private static readonly QRCodeGenerator qrCodeGenerator = new QRCodeGenerator();

	public ECCLevel ECCLevel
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

	public int PixelsPerModule { get; set; }

	public Color DarkColor { get; set; }

	public Color LightColor { get; set; }

	public Bitmap Icon { get; set; }

	public int IconSizePercent { get; set; }

	public int IconBorderWidth { get; set; }

	public bool DrawQuietZones { get; set; }

	public bool ForceUtf8 { get; set; }

	public bool Utf8BOM { get; set; }

	public EciMode EciMode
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

	public int RequestedVersion { get; set; }

	public QRCodeBuilder SetECCLevel(ECCLevel level)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ECCLevel = level;
		return this;
	}

	public QRCodeBuilder SetIcon(Bitmap icon, int iconSizePercent = 15, int iconBorderWidth = 6, bool drawQuietZones = true)
	{
		Icon = icon;
		IconSizePercent = iconSizePercent;
		IconBorderWidth = iconBorderWidth;
		DrawQuietZones = drawQuietZones;
		return this;
	}

	public QRCodeBuilder SetColor(Color? darkColor = null, Color? lightColor = null)
	{
		if (darkColor.HasValue)
		{
			DarkColor = darkColor.Value;
		}
		if (lightColor.HasValue)
		{
			LightColor = lightColor.Value;
		}
		return this;
	}

	public Bitmap Build(byte[] data)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		QRCodeData val = qrCodeGenerator.CreateQrCode(data, ECCLevel);
		try
		{
			return Transfer(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public Bitmap Build(string text)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		QRCodeData val = qrCodeGenerator.CreateQrCode(text, ECCLevel, ForceUtf8, Utf8BOM, EciMode, RequestedVersion);
		try
		{
			return Transfer(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public Stream BuildToStream(string text, ImageFormat format)
	{
		Bitmap bitmap = Build(text);
		return BitmapToString(bitmap, format);
	}

	public Stream BuildToStream(byte[] data, ImageFormat format)
	{
		Bitmap bitmap = Build(data);
		return BitmapToString(bitmap, format);
	}

	private Stream BitmapToString(Bitmap bitmap, ImageFormat format)
	{
		MemoryStream memoryStream = new MemoryStream();
		bitmap.Save(memoryStream, format);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	private Bitmap Transfer(QRCodeData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		QRCode val = new QRCode(data);
		try
		{
			return val.GetGraphic(PixelsPerModule, DarkColor, LightColor, Icon, IconSizePercent, IconBorderWidth, DrawQuietZones, (Color?)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static Stream DefaultBuildToStream(string text, ImageFormat format)
	{
		return new QRCodeBuilder().BuildToStream(text, format);
	}

	public static Stream DefaultBuildToPng(string text)
	{
		return new QRCodeBuilder().BuildToStream(text, ImageFormat.Png);
	}

	public QRCodeBuilder()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ECCLevel = (ECCLevel)1;
		PixelsPerModule = 10;
		DarkColor = Color.Black;
		LightColor = Color.White;
		IconSizePercent = 15;
		IconBorderWidth = 5;
		DrawQuietZones = true;
		RequestedVersion = -1;
	}

	static QRCodeBuilder()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
	}
}
