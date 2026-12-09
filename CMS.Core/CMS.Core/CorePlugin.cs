using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang;
using Ao.Lang.Runtime;
using Ao.Stock;
using CMS.ConfigDb;
using CMS.ConfigDb.UnitOfWork;
using CMS.Core.Authorization;
using CMS.Core.Controllers;
using CMS.Core.Models;
using CMS.Core.Services;
using CMS.DBDynamicAccess;
using CMS.DBDynamicAccess.Abstractions;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.DataPersistence.SQLConfig;
using CMS.DataPersistence.SQLConfig.Models;
using CMS.EventBus;
using CMS.EventBus.Abstractions;
using CMS.EventBus.InMemory;
using CMS.Framework.AOP.Filters;
using CMS.Framework.AOP.Interceptors;
using CMS.Framework.AspNetCore;
using CMS.Framework.AspNetCore.Models.Security;
using CMS.Framework.AspNetCore.Models.SignalR;
using CMS.Framework.AspNetCore.Models.Swagger;
using CMS.Framework.Authorization;
using CMS.Framework.Authorization.Extensions;
using CMS.Framework.Authorization.Models;
using CMS.Framework.DataPipline.Extensions;
using CMS.Framework.Diagnostics;
using CMS.Framework.Diagnostics.Otel;
using CMS.Framework.Expression;
using CMS.Framework.Expression.Abstractions;
using CMS.Framework.Expression.Functions;
using CMS.Framework.Login;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.RuntimeDB;
using CMS.RuntimeDb.Models.Entities;
using CMS.RuntimeDb.UnitOfWork;
using CMS.Unit.Base;
using CMS.Unit.MultipleLanguage;
using CMS.Unit.MultipleLanguage.Repository;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Expressions;
using CMS.Units.UserBehaviorAnalysis;
using Diagnostics.Traces;
using Diagnostics.Traces.DuckDB;
using Diagnostics.Traces.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi.Models;
using NLog;
using NLog.Extensions.Logging;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using OpenTelemetry.Logs;
using Oracle.EntityFrameworkCore.Infrastructure;
using RedLockNet;
using RedLockNet.SERedis;
using RedLockNet.SERedis.Configuration;
using SYC.Plugin;
using SYC.Threading;
using SYC.Tool.Redis.Extensions;
using StackExchange.Redis;
using Structing.AspNetCore;
using Structing.Core;
using Structing.Web;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace CMS.Core;

[EnableApplicationPart]
public class CorePlugin : PluginEntry
{
	internal class ThreadStackCaptcher
	{
		public Thread? thread;

		private TimeSpan delay;

		public ThreadStackCaptcher(TimeSpan delay)
		{
			this.delay = delay;
		}

		public void Start(IBytesStore bytesStore, Microsoft.Extensions.Logging.ILogger logger, IOptions<OtelConfig> options)
		{
			thread = GlobalDiagnostic.StartThreadStackCaptcher(bytesStore, delay, logger, options);
		}
	}

	internal class HubMetting
	{
		private static readonly MethodInfo mapHubMethod = typeof(HubEndpointRouteBuilderExtensions).GetMethod("MapHub", new Type[3]
		{
			typeof(IEndpointRouteBuilder),
			typeof(string),
			typeof(Action<HttpConnectionDispatcherOptions>)
		});

		public static void MapHub(IEndpointRouteBuilder builder, SignalREntrity entrity)
		{
			HubEndpointConventionBuilder obj = (HubEndpointConventionBuilder)mapHubMethod.MakeGenericMethod(entrity.HubType).Invoke(null, new object[3] { builder, entrity.Route, entrity.ConfigureOptions });
			entrity.HubBuilderAction?.Invoke(obj);
		}
	}

	public static bool RedirectToRunPage;

	public override void Register(IRegisteContext context)
	{
		Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
		base.Register(context);
		IServiceCollection services = context.Services;
		IConfiguration config = context.Features.GetConfiguration();
		IPluginEntry rootPlugin = context.Features.Get<IPluginEntry>(FeaturesKey.PluginCollectionKey);
		OtelConfig otel = context.Features.Get<OtelConfig>(FeaturesKey.OtelCollectionKey);
		if (otel.Enable && otel.Exporer.Type == OtelExporerTypes.Local)
		{
			IConfigurationSection section = config.GetSection("OTEL:Local");
			string text = Path.Combine(AppContext.BaseDirectory, section["Folder"]);
			int value = section.GetValue<int>("KeepFileCount");
			long value2 = section.GetValue<long>("PreLimitCount");
			DayOrLimitDatabaseSelector<DuckDBDatabaseCreatedResult> dayOrLimitDatabaseSelector = DuckDBSelectorHelper.CreateDayOrLimitDefault(text, null, null, CompressionLevel.Fastest, value, value2);
			DefaultLocalOtelExporterResult defaultLocalOtelExporterResult = GlobalDiagnostic.AddDefault(dayOrLimitDatabaseSelector, text, "*", null);
			DuckDBBytesManager implementationInstance = new DuckDBBytesManager(dayOrLimitDatabaseSelector);
			context.Services.AddSingleton((IBytesStoreManager)implementationInstance);
			if (otel.EnableException)
			{
				ExceptionMonitor exceptionMonitor = new ExceptionMonitor(defaultLocalOtelExporterResult.Handler);
				exceptionMonitor.CatchMode = ExceptionCatchMode.OnlyHasActivity;
				context.Services.AddSingleton(exceptionMonitor);
			}
			int value3 = config.GetValue<int>("OTEL:Stack:InternalS");
			if (value3 <= 0)
			{
				throw new InvalidOperationException("The OTEL:Stack:InternalS <=0");
			}
			services.Configure<OtelConfig>(config.GetSection("OTEL"));
			context.Services.AddSingleton(new ThreadStackCaptcher(TimeSpan.FromSeconds(value3)));
			context.Services.AddSingleton((IUndefinedDatabaseSelector<DuckDBDatabaseCreatedResult>)dayOrLimitDatabaseSelector);
			context.Services.AddSingleton((ICounterStoreProvider)new DuckDBCounterStoreProvider(dayOrLimitDatabaseSelector));
			context.Services.AddSingleton<EventCounterWatcherManager>();
			context.AddTraceAllSameName("CMS.Core");
		}
		foreach (EventCounterCreaterIdentity identity in KnowsCounterProvider.GetIdentities())
		{
			context.Services.AddSingleton(identity);
		}
		IConfigurationSection section2 = config.GetSection("StatusTrace");
		if (section2.GetValue<bool>("Enable"))
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, section2.GetValue<string>("Folder")));
			section2.GetValue<string>("Name");
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
		}
		services.AddScoped<UserTokenService>();
		services.AddLogging((ILoggingBuilder loggingBuilder) =>
		{
			loggingBuilder.ClearProviders();
			loggingBuilder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
			loggingBuilder.AddConsole();
			loggingBuilder.AddNLog();
			if (otel.Enable && otel.EnableLogs)
			{
				loggingBuilder.AddOpenTelemetry((OpenTelemetryLoggerOptions options) =>
				{
					options.IncludeFormattedMessage = true;
					foreach (Action<OtelConfig, OpenTelemetryLoggerOptions> item in GlobalDiagnostic.LoggerConfiguration)
					{
						item(otel, options);
					}
				});
			}
		});
		services.AddCMSFramework((CMSFrameworkOptions options) =>
		{
			options.EnableQuartzHostedService = true;
			options.EnableQuartzServer = true;
			options.SwaggerGenSetupAction = (SwaggerGenOptions c) =>
			{
				c.DocInclusionPredicate((string name, ApiDescription desc) =>
				{
					if (name == "v1")
					{
						return true;
					}
					return (desc.ActionDescriptor is ControllerActionDescriptor controllerActionDescriptor) ? (Path.GetFileNameWithoutExtension(controllerActionDescriptor.MethodInfo.DeclaringType?.Assembly.Location ?? string.Empty) == name) : (desc.GroupName == name);
				});
				if (rootPlugin != null)
				{
					IEnumerable<IPluginEntry> allPlugin = rootPlugin.GetAllPlugin();
					List<string> list = new List<string>();
					foreach (IPluginEntry item2 in allPlugin)
					{
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item2.GetType().Assembly.Location);
						string version = item2.GetType().Assembly.GetName().Version?.ToString();
						foreach (string item3 in Directory.GetFiles(Path.GetDirectoryName(item2.GetType().Assembly.Location) ?? string.Empty, "*.xml").ToList().AsReadOnly())
						{
							c.IncludeXmlComments(item3, includeControllerXmlComments: true);
						}
						if (!list.Contains(fileNameWithoutExtension))
						{
							c.SwaggerDoc(fileNameWithoutExtension, new OpenApiInfo
							{
								Version = version,
								Title = fileNameWithoutExtension
							});
							list.Add(fileNameWithoutExtension);
						}
					}
					c.DocumentFilter<CustomDocumentFilter>(Array.Empty<object>());
				}
				c.DocumentFilter<SwaggerAddEnumDescriptions>(Array.Empty<object>());
				c.AddSecurityDefinition("X-Project", new OpenApiSecurityScheme
				{
					Name = "X-Project",
					In = ParameterLocation.Header,
					Type = SecuritySchemeType.ApiKey,
					Scheme = "X-Project"
				});
				c.AddSecurityRequirement(new OpenApiSecurityRequirement { 
				{
					new OpenApiSecurityScheme
					{
						Reference = new OpenApiReference
						{
							Type = ReferenceType.SecurityScheme,
							Id = "X-Project"
						},
						Scheme = "X-Project",
						In = ParameterLocation.Header
					},
					Array.Empty<string>()
				} });
				c.CustomSchemaIds((Type x) => x.FullName);
				c.ResolveConflictingActions((IEnumerable<ApiDescription> apiDescriptions) => apiDescriptions.First());
			};
		});
		services.Configure((FormOptions x) =>
		{
			x.ValueLengthLimit = int.MaxValue;
			x.MultipartBodyLengthLimit = 10000000000L;
		});
		services.Configure<TokenInfo>(config.GetSection("TokenInfo"));
		services.AddCoreAuthentication();
		services.AddCustomPolicyAuthorization();
		services.AddSingleton<TraceMiddleware>();
		services.AddCmsV2Authorization((CmsV2AuthorizationOptions options) =>
		{
			options.SlmDomain = string.Empty;
		});
		services.AddRouting((RouteOptions options) =>
		{
			options.LowercaseUrls = true;
		});
		services.AddCors((CorsOptions options) =>
		{
			options.AddPolicy("cors", (CorsPolicyBuilder p) =>
			{
				p.AllowAnyHeader().AllowAnyMethod().AllowCredentials()
					.SetIsOriginAllowed((string x) => true);
			});
		});
		services.AddScoped<IAuthenticateService, JWTAuthenticationService>();
		services.AddScoped<IAuthorizationHandler, CMSAuthorizationHandler>();
		services.AddScoped<RuntimeDbUnitOfWork>();
		services.AddScoped<ConfigDbUnitOfWork>();
		services.AddScoped<TransactionInterceptor<RuntimeDbUnitOfWork>>();
		services.AddTransient<LogExceptionInterceptor>();
		services.AddSingleton((Func<IServiceProvider, IDataRuntimeConfig>)((IServiceProvider provider) =>
		{
			IConfiguration requiredService = provider.GetRequiredService<IConfiguration>();
			string dbProvider = requiredService["DatabaseType"];
			string databaseVersion = requiredService["DatabaseVersion"] ?? string.Empty;
			string? originConnectionString = config["ConnectionString:Runtime"];
			string sqliteFolder = config["ConnectionString:SqliteStore"] ?? string.Empty;
			DataRuntimeConfig dataRuntimeConfig = new DataRuntimeConfig(originConnectionString, sqliteFolder, databaseVersion)
			{
				SqliteStockIntangible.Default,
				SqlServerStockIntangible.Default,
				MySqlStockIntangible.Default,
				MariaDBStockIntangible.Default,
				OracleStockIntangible.Default,
				NpgSqlStockIntangible.Default
			};
			dataRuntimeConfig.CurrentIntangible = (IStockIntangible)dataRuntimeConfig.Cast<IEngineCodeProvider>().FirstOrDefault((IEngineCodeProvider x) => string.Equals(dbProvider, x.EngineCode, StringComparison.OrdinalIgnoreCase));
			return dataRuntimeConfig;
		}));
		services.AddScoped((IServiceProvider provider) => provider.GetRequiredService<IDataRuntimeConfig>().CurrentIntangible);
		services.AddScoped((IServiceProvider provider) => provider.GetRequiredService<IDataRuntimeConfig>().GetCurrentProvider());
		services.AddDbContext<RuntimeDbContext>((IServiceProvider provider, DbContextOptionsBuilder optionsBuilder) =>
		{
			IDataRuntimeConfig requiredService = provider.GetRequiredService<IDataRuntimeConfig>();
			string database = (provider.GetRequiredService<IProjectAccessor>().GetProjectAsync().ConfigureAwait(continueOnCapturedContext: false)
				.GetAwaiter()
				.GetResult() ?? throw new ProjectNotFoundException()).Info.Id.ToLower() + "_runtime";
			string connectionString = requiredService.CreateConnectionString(database);
			ConfigDbContextModel context2 = null;
			if (KnowsDbCode.IsMysql(requiredService.EngineCode))
			{
				context2 = ((!requiredService.DatabaseVersion.StartsWith("5")) ? new MySqlConfigDbContextModel
				{
					ConnectionString = connectionString,
					ServerVersion = MySqlServerVersion.LatestSupportedServerVersion,
					OptionBuilder = (MySqlDbContextOptionsBuilder x) =>
					{
						x.MigrationsAssembly("CMS.RuntimeDb.MySql");
					}
				} : new MySqlConfigDbContextModel
				{
					ConnectionString = connectionString,
					ServerVersion = MySqlServerVersion.LatestSupportedServerVersion,
					OptionBuilder = (MySqlDbContextOptionsBuilder x) =>
					{
						x.MigrationsAssembly("CMS.RuntimeDb.MySql5");
					}
				});
			}
			else if (KnowsDbCode.IsSqlServer(requiredService.EngineCode))
			{
				context2 = new SqlServerConfigDbContextModel
				{
					ConnectionString = connectionString,
					OptionBuilder = (SqlServerDbContextOptionsBuilder x) =>
					{
						x.MigrationsAssembly("CMS.RuntimeDb.SqlServer");
					}
				};
			}
			else if (KnowsDbCode.IsMariaDB(requiredService.EngineCode))
			{
				context2 = new MySqlConfigDbContextModel
				{
					ConnectionString = connectionString,
					ServerVersion = MariaDbServerVersion.LatestSupportedServerVersion,
					OptionBuilder = (MySqlDbContextOptionsBuilder x) =>
					{
						x.MigrationsAssembly("CMS.RuntimeDb.MariaDb");
					}
				};
			}
			else if (KnowsDbCode.IsSqlite(requiredService.EngineCode))
			{
				context2 = new SqliteConfigDbContextModel
				{
					ConnectionString = connectionString,
					OptionBuilder = (SqliteDbContextOptionsBuilder x) =>
					{
						x.MigrationsAssembly("CMS.RuntimeDb.Sqlite");
					}
				};
			}
			else if (KnowsDbCode.IsPostgreSql(requiredService.EngineCode))
			{
				AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", isEnabled: true);
				context2 = new NpgsqlConfigDbContextModel
				{
					ConnectionString = connectionString,
					OptionBuilder = (NpgsqlDbContextOptionsBuilder x) =>
					{
						x.MigrationsAssembly("CMS.RuntimeDb.Postgres");
					}
				};
			}
			else if (KnowsDbCode.IsOracle(requiredService.EngineCode))
			{
				context2 = new OracleConfigDbContextModel
				{
					ConnectionString = connectionString,
					OptionBuilder = (OracleDbContextOptionsBuilder x) =>
					{
						x.MigrationsAssembly("CMS.RuntimeDb.Oracle");
					}
				};
			}
			requiredService.CurrentIntangible.Config(ref optionsBuilder, context2);
			optionsBuilder.UseSnakeCaseNamingConvention();
		});
		services.AddIdentity<CMSUser, CMSRole>((IdentityOptions options) =>
		{
			options.Password.RequireDigit = false;
			options.Password.RequiredLength = 0;
			options.Password.RequiredUniqueChars = 0;
			options.Password.RequireLowercase = false;
			options.Password.RequireNonAlphanumeric = false;
			options.Password.RequireUppercase = false;
		}).AddEntityFrameworkStores<RuntimeDbContext>().AddTokenProvider<DataProtectorTokenProvider<CMSUser>>(TokenOptions.DefaultProvider);
		services.AddScoped<UserLoginService<CMSUser>>();
		services.AddMemoryCache();
		services.AddSingleton(new LoginRuleGroup<CMSUser>
		{
			new PasswordLoginRule<CMSUser>()
		});
		services.AddRedisClient((RedisClientOptions options) =>
		{
			options.EndPoint = config["RedisClientOptions:EndPoint"];
			options.Password = config["RedisClientOptions:Password"];
			options.ConnectTimeout = config.GetValue<int>("RedisClientOptions:ConnectTimeout");
		});
		ConfigurationOptions redisOptions = new ConfigurationOptions
		{
			EndPoints = { config["RedisClientOptions:EndPoint"] },
			Password = config["RedisClientOptions:Password"],
			ConnectTimeout = config.GetValue<int>("RedisClientOptions:ConnectTimeout")
		};
		services.AddSingleton((Func<IServiceProvider, IConnectionMultiplexer>)((IServiceProvider p) => ConnectionMultiplexer.Connect(redisOptions)));
		services.AddSingleton((Func<IServiceProvider, IDistributedLockFactory>)((IServiceProvider p) => RedLockFactory.Create(new RedLockMultiplexer[1]
		{
			new RedLockMultiplexer(p.GetRequiredService<IConnectionMultiplexer>())
		})));
		services.AddScoped((IServiceProvider x) => x.GetRequiredService<IConnectionMultiplexer>().GetDatabase());
		services.AddSignalR((HubOptions options) =>
		{
			options.MaximumReceiveMessageSize = 1048576L;
		}).AddJsonProtocol((JsonHubProtocolOptions options) =>
		{
			options.PayloadSerializerOptions.Converters.Add(DateTimeJsonConverter.Instance);
			options.PayloadSerializerOptions.Converters.Add(new ReceivedEntityJsonConverter());
			options.PayloadSerializerOptions.NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals;
		});
		services.AddProjectWithHttp();
		services.AddSQLiteProjectFile();
		context.Services.AddDbContext<ConfigDbContext>((IServiceProvider provider, DbContextOptionsBuilder optionsBuilder) =>
		{
			CMS.Project.Project result = provider.GetRequiredService<IProjectAccessor>().GetProjectAsync().ConfigureAwait(continueOnCapturedContext: false)
				.GetAwaiter()
				.GetResult();
			if (result == null || !File.Exists(result.FilePath))
			{
				throw new ProjectNotFoundException();
			}
			SqliteConnectionStringBuilder sqliteConnectionStringBuilder = new SqliteConnectionStringBuilder
			{
				DataSource = result.FilePath,
				Mode = SqliteOpenMode.ReadWrite,
				Pooling = false
			};
			optionsBuilder.UseSqlite(sqliteConnectionStringBuilder.ConnectionString);
		});
		services.AddSingleton((IServiceProvider p) => new LanguageManager
		{
			LangService = p.GetRequiredService<ILanguageService>()
		});
		services.AddViewRepository<ConfigDbContext>();
		services.AddViewService();
		services.AddVariableRepository<ConfigDbContext>();
		services.AddVariableService();
		services.AddDataConfigRepository<ConfigDbContext>();
		services.AddDataConfigService();
		services.AddMultipleLanguageRepository<ConfigDbContext>();
		services.AddMultipleLanguageService();
		services.AddSingleton<IEventBus, InMemoryEventBus>();
		services.AddSingleton<IEventBusSubscriptionsManager, InMemoryEventBusSubscriptionsManager>();
		services.AddBase<ConfigDbContext>();
		services.AddDataExtensions();
		services.AddVariableExtensions();
		services.AddDataPipline();
		services.AddUserBehaviorAnalysis();
		services.AddSingleton<AggregationQueryConditionConverter>();
		services.AddSingleton<MySqlAggregationQueryConditionHelper>();
		services.AddSingleton<SQLServerAggregationQueryConditionHelper>();
		services.AddSingleton<PostgreSqlAggregationQueryConditionHelper>();
		services.AddSingleton<SqliteAggregationQueryConditionHelper>();
		services.AddScoped<IProjectRuntimeMigrator, RuntimDbProjectRuntimeMigrator>();
		services.AddScoped<IProjectRuntimeMigrator, ConfigDbProjectRuntimeMigrator>();
		services.AddControllers((MvcOptions options) =>
		{
			options.Filters.Add(typeof(CMSResultFilter));
		});
		services.AddSingleton<LogManageService>();
		services.AddScoped<IProjectConnectionStringProvider, ProjectConnectionStringProvider>();
		services.AddTransient<ExpressionInterpreterBuilder>();
		services.AddSingleton((IServiceProvider provider) => provider.GetRequiredService<ExpressionInterpreterBuilder>().Build());
		services.AddSingleton<IExpressionFunctionProvider, ContextFunctionsProvider>();
		services.AddSingleton<IExpressionExecutor, ExpressionExecutor>();
		services.AddSingleton<IAuthorizationSubscriber, ProjectServiceAuthorizationSubscriber>();
		services.AddSingleton<IProjectServiceValidator, ProjectServiceAuthorizationValidator>();
		services.AddTransient<IDBDynamicAccessorFactory, DBDynamicAccessorFactory>();
	}

	public override Task ReadyAsync(IReadyContext context)
	{
		IApplicationBuilder app = context.Features.GetApplicationBuilder();
		context.Features.GetServicePicker();
		ICorsService corsService = context.GetRequiredService<ICorsService>();
		ICorsPolicyProvider corsPolicyProvider = context.GetRequiredService<ICorsPolicyProvider>();
		ILoggerFactory requiredService = app.ApplicationServices.GetRequiredService<ILoggerFactory>();
		OtelConfig otelConfig = context.Features.Get<OtelConfig>(FeaturesKey.OtelCollectionKey);
		if (otelConfig.Enable && otelConfig.EnableMetric)
		{
			app.UseOpenTelemetryPrometheusScrapingEndpoint();
		}
		app.UseStaticShareLoggerFactory(requiredService);
		app.UseErrorMonitor();
		app.UseExceptionMonitor();
		app.UseMiddleware<TraceMiddleware>(Array.Empty<object>());
		app.UseCors("cors");
		app.UseResponseCompression();
		app.Use((HttpContext httpContext, RequestDelegate next) =>
		{
			if (httpContext.Request.Path == (PathString)"/" && RedirectToRunPage && !httpContext.Request.Query.Keys.Any((string p) => p == "vision"))
			{
				httpContext.Response.Redirect("?vision#/running/project/0/page", permanent: false);
				return Task.CompletedTask;
			}
			return next(httpContext);
		});
		app.UseDefaultFiles();
		app.UseStaticFiles(new StaticFileOptions
		{
			ServeUnknownFileTypes = true,
			OnPrepareResponse = (StaticFileResponseContext ctx) =>
			{
				CorsPolicy result = corsPolicyProvider.GetPolicyAsync(ctx.Context, "cors").ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
					.GetResult();
				CorsResult result2 = corsService.EvaluatePolicy(ctx.Context, result);
				corsService.ApplyResult(result2, ctx.Context.Response);
				if (ctx.Context.Request.Path.StartsWithSegments("/assets", out var remaining) && remaining.HasValue && IsAssetsLevelOneDirectory(remaining.Value))
				{
					ctx.Context.Response.Headers[HeaderNames.CacheControl] = "public,max-age=86400";
				}
				else
				{
					ctx.Context.Response.Headers[HeaderNames.CacheControl] = "no-cache";
				}
			}
		});
		IEnumerable<string> groups = from x in app.ApplicationServices.GetRequiredService<IPluginEntry>().GetAllPlugin()
			select Path.GetFileNameWithoutExtension(x.GetType().Assembly.Location);
		app.UseSwaggerWithVersioning(null, (SwaggerUIOptions options2) =>
		{
			options2.InjectStylesheet("/swagger-ui/theme-material.css");
		}, groups);
		Microsoft.AspNetCore.Builder.WebSocketOptions options = new Microsoft.AspNetCore.Builder.WebSocketOptions
		{
			KeepAliveInterval = TimeSpan.FromMinutes(2.0)
		};
		app.UseWebSockets(options);
		app.UseRouting();
		app.UseDynamicProjectCheck();
		app.UseAuthentication();
		app.UseAuthorization();
		app.UseCmsV2Authorization(() =>
		{
			IEnumerable<IProjectService> services = context.GetServices<IProjectService>();
			return (services == null || !services.Any()) ? Enumerable.Empty<KeyValuePair<string, (bool, bool)>>() : services.Select((IProjectService o) => new KeyValuePair<string, (bool, bool)>(o.Key, (o.AuthRequired, o.AllowBaseAuth)));
		});
		app.UseEndpoints((IEndpointRouteBuilder endpoints) =>
		{
			endpoints.MapHealthChecks("/health").RequireAuthorization();
			endpoints.MapControllers();
			endpoints.MapCmsV2Authorization();
			IEnumerable<SignalREntrity> enumerable = null;
			try
			{
				enumerable = app.ApplicationServices.GetServices<SignalREntrity>();
			}
			catch (Exception)
			{
			}
			if (enumerable != null)
			{
				foreach (SignalREntrity item in enumerable)
				{
					HubMetting.MapHub(endpoints, item);
				}
			}
		});
		app.UseDataPipline();
		app.UseUserBehaviorAnalysis();
		return base.ReadyAsync(context);
	}

	public override async Task AfterReadyAsync(IReadyContext context)
	{
		new DiagnosticsModel();
		context.GetRequiredService<ILanguageService>().ReBuild();
		context.GetRequiredService<LogManageService>();
		context.GetRequiredService<IHostApplicationLifetime>().ApplicationStarted.Register(() =>
		{
			try
			{
				IProjectRunner requiredService4 = context.GetRequiredService<IProjectRunner>();
				if (requiredService4.Current != null && requiredService4.CurrentState == ProjectState.Started)
				{
					(bool, string) result = context.GetRequiredService<IProjectServiceRunner>().StartServiceAsync().ConfigureAwait(continueOnCapturedContext: false)
						.GetAwaiter()
						.GetResult();
					InfoController.serviceResult = result;
				}
			}
			catch (Exception exception)
			{
				context.GetRequiredService<ILogger<CorePlugin>>().LogError(exception, "Project service start error");
			}
			finally
			{
				InfoController.isReady = true;
			}
		});
		context.GetRequiredService<IHostApplicationLifetime>().ApplicationStopped.Register(() =>
		{
			LogManager.Shutdown();
		});
		EventCounterWatcherManager mgrs = context.GetService<EventCounterWatcherManager>();
		if (mgrs != null)
		{
			IEnumerable<EventCounterCreaterIdentity> services = context.GetServices<EventCounterCreaterIdentity>();
			foreach (EventCounterCreaterIdentity item in services)
			{
				EventCounterWacher watcher = new EventCounterWacher(TimeSpan.FromSeconds(1.0), item, mgrs.CounterStoreProvider);
				await watcher.InitializeAsync();
				mgrs.Add(watcher);
			}
		}
		ThreadStackCaptcher service = context.GetService<ThreadStackCaptcher>();
		if (service != null)
		{
			IOptions<OtelConfig> requiredService = context.GetRequiredService<IOptions<OtelConfig>>();
			IBytesStoreManager requiredService2 = context.GetRequiredService<IBytesStoreManager>();
			ILogger<ThreadStackCaptcher> requiredService3 = context.GetRequiredService<ILogger<ThreadStackCaptcher>>();
			IBytesStore orAdd = requiredService2.GetOrAdd("threads");
			service.Start(orAdd, requiredService3, requiredService);
		}
		await base.AfterReadyAsync(context);
	}

	/// <summary>
	/// 判断路径是否为assets目录下的一级目录
	/// </summary>
	/// <param name="path"></param>
	/// <returns></returns>
	private bool IsAssetsLevelOneDirectory(string path)
	{
		ReadOnlySpan<char> readOnlySpan = path;
		int num = 0;
		ReadOnlySpan<char> readOnlySpan2 = readOnlySpan;
		for (int i = 0; i < readOnlySpan2.Length; i++)
		{
			if (readOnlySpan2[i] == '/')
			{
				num++;
				if (num > 1)
				{
					return false;
				}
			}
		}
		return num == 1;
	}
}
