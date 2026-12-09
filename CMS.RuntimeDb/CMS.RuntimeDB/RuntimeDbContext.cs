using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Xml;
using CMS.Framework.Models.ObjectExtending;
using CMS.RuntimeDb.Models.Entities;
using CMS.RuntimeDb.Models.Entities.Formulas;
using CMS.Unit.Debugs.Models.Entities;
using CMS.Unit.RuntimeValue.Models.Entities;
using CMS.Unit.ScheduledTask.Models.Entities;
using CMS.Unit.Trend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CMS.RuntimeDB;

public class RuntimeDbContext : IdentityDbContext<CMSUser, CMSRole, Guid, CMSUserClaim, CMSUserRole, CMSUserLogin, CMSRoleClaim, CMSUserToken>
{
	public DbSet<VarData> VarData { get; set; }

	public DbSet<CMSUserClaimDefinition> CMSUserClaimDefinition { get; set; }

	public DbSet<DeviceLog> DeviceLog { get; set; }

	public DbSet<LoginLog> LoginLog { get; set; }

	public DbSet<ModuleLog> ModuleLog { get; set; }

	public DbSet<Organization> Organization { get; set; }

	public DbSet<OrganizationClaim> OrganizationClaim { get; set; }

	public DbSet<PasswordHistory> PasswordHistory { get; set; }

	public DbSet<CurveGroup> CurveGroup { get; set; }

	public DbSet<CurveGroupTrigger> CurveGroupTrigger { get; set; }

	public DbSet<Curve> Curve { get; set; }

	public DbSet<CurveBusinessLabel> CurveBusinessLabel { get; set; }

	public DbSet<CurveAnalysis> CurveAnalysis { get; set; }

	public DbSet<RuntimeFormula> RuntimeFormulas { get; set; }

	public DbSet<RuntimeFormulaApplyRecord> RuntimeFormulaApplyRecords { get; set; }

	public DbSet<ScheduledLog> ScheduledLogs => Set<ScheduledLog>();

	public DbSet<DataDebug> DataDebugs => Set<DataDebug>();

	public DbSet<EventDebug> EventDebugs => Set<EventDebug>();

	public RuntimeDbContext(DbContextOptions<RuntimeDbContext> options)
		: base((DbContextOptions)options)
	{
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity((EntityTypeBuilder<CMSUser> b) =>
		{
			b.HasIndex((CMSUser i) => i.UserName).IsUnique();
			b.Property((CMSUser e) => e.ExtraProperties).HasConversion((CMSExtraPropertyDictionary v) => JsonSerializer.Serialize(v), (string v) => JsonSerializer.Deserialize<CMSExtraPropertyDictionary>(v));
		});
		modelBuilder.Entity<CMSUserClaimDefinition>().HasIndex((CMSUserClaimDefinition i) => i.Name).IsUnique();
		modelBuilder.Entity<CMSUserClaim>().HasIndex("UserId", "ClaimType").IsUnique();
		modelBuilder.Entity<CMSRole>().HasIndex((CMSRole i) => i.Name).IsUnique();
		modelBuilder.Entity<CMSRoleClaim>().HasIndex("RoleId", "ClaimType").IsUnique();
		modelBuilder.Entity<CMSUserRole>().HasKey("UserId", "RoleId");
		modelBuilder.Entity<Organization>().HasIndex("Name", "ParentId").IsUnique();
		modelBuilder.Entity<OrganizationRole>().HasKey("OrganizationId", "RoleId");
		modelBuilder.Entity<DeviceLog>().HasIndex((DeviceLog i) => i.RecordTime);
		modelBuilder.Entity<LoginLog>().HasIndex((LoginLog i) => i.RecordTime);
		modelBuilder.Entity<ModuleLog>().HasIndex((ModuleLog i) => i.RecordTime);
		modelBuilder.Entity<CMSRole>().HasData(new CMSRole
		{
			Id = Guid.Parse("1A52780A-C7AC-436C-8EDE-AEC80F8E6631"),
			Name = "Tourist",
			Remark = string.Empty,
			Sort = 1,
			UpdateTime = DateTime.Parse("1970-1-1 00:00:00"),
			NormalizedName = "TOURIST",
			ConcurrencyStamp = "79a6dfb3-cd78-4a93-859a-a497bb8ce9e8"
		});
		modelBuilder.Entity<VarData>().Property((VarData e) => e.ExitClientValue).HasConversion((Dictionary<string, string> v) => JsonSerializer.Serialize(v), (string v) => JsonSerializer.Deserialize<Dictionary<string, string>>(v));
		modelBuilder.Entity<CurveGroup>().Property((CurveGroup e) => e.RealTimeConfigEnabled).HasDefaultValue(true)
			.ValueGeneratedNever();
		modelBuilder.Entity<DataDebug>().HasIndex((DataDebug i) => i.RecordTime);
		modelBuilder.Entity((EntityTypeBuilder<EventDebug> b) =>
		{
			b.HasIndex((EventDebug i) => i.RecordTime);
			b.Property((EventDebug e) => e.Items).HasConversion((List<EventDebugItem> v) => JsonSerializer.Serialize(v), (string v) => JsonSerializer.Deserialize<List<EventDebugItem>>(v));
		});
	}

	private List<XmlDocument> LoadAllDocument(string path)
	{
		List<XmlDocument> list = new List<XmlDocument>();
		foreach (string item in Directory.EnumerateFiles(path, "*.xml", SearchOption.TopDirectoryOnly))
		{
			using FileStream inStream = File.OpenRead(item);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(inStream);
			list.Add(xmlDocument);
		}
		return list;
	}

	private string? CreateXmlAndSelect(Type type, Type typeOverride, string path)
	{
		XmlDocument xmlDocument = CreateXmlDocument(type);
		if (xmlDocument == null)
		{
			xmlDocument = CreateXmlDocument(typeOverride);
			if (xmlDocument == null)
			{
				return null;
			}
		}
		return xmlDocument.SelectSingleNode(path)?.InnerText?.Trim();
	}

	private XmlDocument? CreateXmlDocument(Type type)
	{
		AssemblyName name = type.Assembly.GetName();
		string directoryName = Path.GetDirectoryName(new Uri(name.CodeBase).AbsolutePath);
		if (!string.IsNullOrEmpty(directoryName))
		{
			string path = Path.Combine(directoryName, name.Name + ".xml");
			if (File.Exists(path))
			{
				using (FileStream inStream = File.OpenRead(path))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(inStream);
					return xmlDocument;
				}
			}
		}
		return null;
	}
}
