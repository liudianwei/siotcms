using CMS.Plugin.View.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Explorer.Plugin.View;

internal class GalleryDbContext : DbContext
{
	public DbSet<ViewImage> ViewImages => Set<ViewImage>();

	public DbSet<ViewImageGroup> ViewImageGroups => Set<ViewImageGroup>();

	public GalleryDbContext(DbContextOptions<GalleryDbContext> options)
		: base(options)
	{
	}
}
