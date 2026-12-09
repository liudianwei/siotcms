using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Framework.AspNetCore.Models.SignalR;
using CMS.Plugin.View;
using CMS.Plugin.View.Hubs;
using CMS.Plugin.View.Repositories;
using CMS.Plugin.View.Services;
using CMS.Project.Abstractions;
using CMS.Unit.Peripheral;
using CMS.Unit.Peripheral.Abstractions;
using CMS.Unit.Peripheral.Respository;
using CMS.Unit.Peripheral.Respository.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Explorer.Plugin.View;

[EnableApplicationPart]
public class ViewPlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		IServiceCollection services = context.Services;
		services.AddDbContext<GalleryDbContext>((DbContextOptionsBuilder optionsBuilder) =>
		{
			optionsBuilder.UseSqlite("Data Source=" + Path.Combine(AppContext.BaseDirectory, "data", "gallery.db"));
		});
		services.AddScoped<IViewImageGalleryService, ViewImageGalleryService>();
		services.AddScoped<IViewImageGroupRepository, ViewImageGroupRepository<GalleryDbContext>>();
		services.AddScoped<IViewImageRepository, ViewImageRepository<GalleryDbContext>>();
		services.AddScoped<AssetService>();
		services.AddScoped<PeripheralDataSource>();
		services.AddScoped<IPeripheralRespository, PeripheralRespository<ConfigDbContext>>();
		services.AddScoped<IPeripheralCapabilityRespository, PeripheralCapabilityRespository<ConfigDbContext>>();
		services.AddSingleton((IPeripheralProcesserFactory)ThermalImagingPeripheralProcesserFactory.Instance);
		services.AddSingleton<RealtimeStreamSessionManager>();
		services.AddSingleton<PlaybackStreamSessionManager>();
		context.Services.AddSingleton<IProjectService, PeripheralProjectService>();
		context.Services.AddSingleton<PeripheralManager>();
		context.Services.AddSingleton(new SignalREntrity(typeof(PeripheralHub), "/hubs/v1/peripheral"));
		base.Register(context);
	}

	/// <summary>
	/// 完成创建
	/// </summary>
	/// <param name="context"></param>
	/// <returns></returns>
	public override Task ReadyAsync(IReadyContext context)
	{
		string path = Path.Combine(AppContext.BaseDirectory, "data");
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		using (IServiceScope serviceScope = context.CreateScope())
		{
			serviceScope.ServiceProvider.GetRequiredService<GalleryDbContext>().Database.EnsureCreated();
		}
		AssetService.Decompression(null);
		string path2 = Path.Combine(Path.GetDirectoryName(typeof(ViewPlugin).Assembly.Location), "HCNetSDKCom");
		string directoryName = Path.GetDirectoryName(Path.Combine(Assembly.GetEntryAssembly().Location));
		foreach (string item in Directory.EnumerateFiles(path2))
		{
			File.Copy(item, Path.Combine(directoryName, Path.GetFileName(item)), overwrite: true);
		}
		MigrateAssetDirectories();
		return base.ReadyAsync(context);
	}

	/// <summary>
	/// 整理原图片库、资源库目录
	/// </summary>
	private void MigrateAssetDirectories()
	{
		string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
		string path2 = Path.Combine(path, "assets");
		string text = Path.Combine(path, "images");
		string text2 = Path.Combine(text, "我的");
		if (Directory.Exists(text2))
		{
			try
			{
				Directory.Move(text2, Path.Combine(path2, "我的"));
			}
			catch (Exception)
			{
			}
		}
		if (Directory.Exists(text))
		{
			Directory.Delete(text, recursive: true);
		}
		string path3 = Path.Combine(path, "images-order");
		if (Directory.Exists(path3))
		{
			Directory.Delete(path3, recursive: true);
		}
		string path4 = Path.Combine(path2, "布局框架");
		if (Directory.Exists(path4))
		{
			Directory.Delete(path4, recursive: true);
		}
		string path5 = Path.Combine(path2, "套件资源");
		if (Directory.Exists(path5))
		{
			Directory.Delete(path5, recursive: true);
		}
	}
}
