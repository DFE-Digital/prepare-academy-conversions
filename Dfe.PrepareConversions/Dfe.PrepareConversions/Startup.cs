using Dfe.Academisation.CorrelationIdMiddleware;
using Dfe.PrepareConversions.Authorization;
using Dfe.PrepareConversions.Configuration;
using Dfe.PrepareConversions.Consumers;
using Dfe.PrepareConversions.Data.Features;
using Dfe.PrepareConversions.Data.Models;
using Dfe.PrepareConversions.Data.Services;
using Dfe.PrepareConversions.Data.Services.AzureAd;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Middleware;
using Dfe.PrepareConversions.Models;
using Dfe.PrepareConversions.Routing;
using Dfe.PrepareConversions.Security;
using Dfe.PrepareConversions.Services;
using Dfe.PrepareConversions.Utils;
using Dfe.PrepareTransfers.Web.BackgroundServices;
using Dfe.PrepareTransfers.Web.Services;
using Dfe.PrepareTransfers.Web.Services.Interfaces;
using GovUK.Dfe.FlexForms.Domain.Models.Messaging;
using GovUK.Dfe.CoreLibs.Messaging.Contracts.Entities.Topics;
using GovUK.Dfe.CoreLibs.Messaging.Contracts.Exceptions;
using GovUK.Dfe.CoreLibs.Messaging.Contracts.Messages.Events;
using GovUK.Dfe.CoreLibs.Messaging.MassTransit.Extensions;
using GovUK.Dfe.ExternalApplications.Api.Client;
using GovUK.Dfe.ExternalApplications.Api.Client.Contracts;
using GovUK.Dfe.ExternalApplications.Api.Client.Extensions;
using MassTransit;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.FeatureManagement;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using StackExchange.Redis;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;
using System.Threading.Tasks;

using GovUK.Dfe.PersonsApi.Client;
using GovUK.Dfe.PersonsApi.Client.Contracts;
using GovUK.Dfe.PersonsApi.Client.Extensions;
using Dfe.PrepareConversions.Data.Services.Person;

namespace Dfe.PrepareConversions;

[ExcludeFromCodeCoverage]
public class Startup
{
   private readonly TimeSpan _authenticationExpiration;

   public Startup(IConfiguration configuration)
   {
      Configuration = configuration;

      _authenticationExpiration = TimeSpan.FromMinutes(int.Parse(Configuration["AuthenticationExpirationInMinutes"] ?? "60"));
   }

   private IConfiguration Configuration { get; }

   private IConfigurationSection GetConfigurationSectionFor<T>()
   {
      string sectionName = typeof(T).Name.Replace("Options", string.Empty);
      return Configuration.GetRequiredSection(sectionName);
   }

   private T GetTypedConfigurationFor<T>()
   {
      return GetConfigurationSectionFor<T>().Get<T>();
   }

   public void ConfigureServices(IServiceCollection services)
   {
      services.AddFeatureManagement();

      string appInsightsConnectionString = Configuration["ApplicationInsights:ConnectionString"];
      if (!string.IsNullOrWhiteSpace(appInsightsConnectionString))
         services.AddApplicationInsightsTelemetry();
      services.AddHealthChecks();
      services
         .AddRazorPages(options =>
         {
            options.Conventions.AuthorizeFolder("/");
            options.Conventions.AllowAnonymousToPage("/public/maintenance");
            options.Conventions.AllowAnonymousToPage("/public/accessibilitystatement");
            options.Conventions.AllowAnonymousToPage("/public/cookiepreferences");
            options.Conventions.AddAreaPageRoute("Transfers", "/Index", "/transfers");
            options.Conventions.AuthorizeAreaFolder("Transfers", "/");
         })
         .AddViewOptions(options =>
         {
            options.HtmlHelperOptions.ClientValidationEnabled = false;
         }).AddMvcOptions(options =>
         {
            options.MaxModelValidationErrors = 50;
            options.Filters.Add(new MaintenancePageFilter(Configuration));
         });

      services.AddControllersWithViews()
         .AddMicrosoftIdentityUI();

      // Enforce HTTPS in ASP.NET Core
      // @link https://learn.microsoft.com/en-us/aspnet/core/security/enforcing-ssl?
      services.AddHsts(options =>
      {
         options.Preload = true;
         options.IncludeSubDomains = true;
         options.MaxAge = TimeSpan.FromDays(365);
      });

      services.AddScoped(sp => sp.GetService<IHttpContextAccessor>()?.HttpContext?.Session);

      if (Configuration.GetValue<bool>("EnableDistributedCache"))
      {
         // Configure Redis Based Distributed Session
         var redisConfigurationOptions = ConfigurationOptions.Parse(Configuration["ConnectionStrings:RedisCache"]);
         redisConfigurationOptions.AsyncTimeout = 15000;
         redisConfigurationOptions.SyncTimeout = 15000;

         // https://stackexchange.github.io/StackExchange.Redis/ThreadTheft.html
         ConnectionMultiplexer.SetFeatureFlag("preventthreadtheft", true);

         IConnectionMultiplexer redisConnectionMultiplexer = ConnectionMultiplexer.Connect(redisConfigurationOptions);

         services.AddStackExchangeRedisCache(redisCacheConfig =>
         {
            redisCacheConfig.ConfigurationOptions = redisConfigurationOptions;
            redisCacheConfig.ConnectionMultiplexerFactory = () => Task.FromResult(redisConnectionMultiplexer);
            redisCacheConfig.InstanceName = "redis-master";
         });
      }

      services.AddSession(options =>
      {
         options.IdleTimeout = _authenticationExpiration;
         options.Cookie.Name = ".ManageAnAcademyConversion.Session";
         options.Cookie.IsEssential = true;
         options.Cookie.HttpOnly = true;

         if (string.IsNullOrWhiteSpace(Configuration["CI"]))
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
      });
      services.AddHttpContextAccessor();

      services.AddAuthorization(options => { options.DefaultPolicy = SetupAuthorizationPolicyBuilder().Build(); });

      services.AddMicrosoftIdentityWebAppAuthentication(Configuration);
      services.Configure<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme,
         options =>
         {
            options.AccessDeniedPath = "/access-denied";
            options.Cookie.Name = ".ManageAnAcademyConversion.Login";
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
            options.ExpireTimeSpan = _authenticationExpiration;
            options.SlidingExpiration = true;

            if (string.IsNullOrEmpty(Configuration["CI"]))
               options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
         });

      services.AddScoped<IApiClient, ApiClient>();
      services.AddSingleton<PathFor>();

      services.AddHttpClient(DfeHttpClientFactory.TramsClientName, (sp, client) =>
      {
         TramsApiOptions tramsApiOptions = GetTypedConfigurationFor<TramsApiOptions>();
         client.BaseAddress = new Uri(tramsApiOptions.Endpoint);
         client.DefaultRequestHeaders.Add("ApiKey", tramsApiOptions.ApiKey);
         client.DefaultRequestHeaders.Add("User-Agent", "PrepareConversions/1.0");

      });

      services.AddHttpClient(DfeHttpClientFactory.AcademisationClientName, (sp, client) =>
      {
         AcademisationApiOptions apiOptions = GetTypedConfigurationFor<AcademisationApiOptions>();
         client.BaseAddress = new Uri(apiOptions.BaseUrl);
         client.DefaultRequestHeaders.Add("x-api-key", apiOptions.ApiKey);
         client.DefaultRequestHeaders.Add("User-Agent", "PrepareConversions/1.0");
      });

      services.AddPersonsApiClient<IEstablishmentsClient, EstablishmentsClient>(Configuration);
      services.AddScoped<IPersonApiEstablishmentsService, PersonApiEstablishmentsService>();

      services.Configure<ServiceLinkOptions>(GetConfigurationSectionFor<ServiceLinkOptions>());
      services.Configure<AzureAdOptions>(GetConfigurationSectionFor<AzureAdOptions>());
      services.Configure<ApplicationInsightsOptions>(GetConfigurationSectionFor<ApplicationInsightsOptions>());
      services.Configure<DataProtectionOptions>(GetConfigurationSectionFor<DataProtectionOptions>());

      services.AddDataProtectionService(GetTypedConfigurationFor<DataProtectionOptions>());

      services.AddScoped<ErrorService>();
      services.AddScoped<IGetEstablishment, EstablishmentService>();
      services.Decorate<IGetEstablishment, GetEstablishmentItemCacheDecorator>();
      services.AddScoped<SchoolPerformanceService>();
      services.AddScoped<SchoolOverviewService>();
      services.AddScoped<KeyStagePerformanceService>();
      services.AddScoped<ITrustsRepository, TrustsRepository>();
      services.AddScoped<IProjectGroupsRepository, ProjectGroupsRepository>();
      services.AddScoped<ISignificantChangeProjectRepository, SignificantChangeProjectRepository>();
      services.AddScoped<IRoleCapablitiesRepository, RoleCapablitiesRepository>();
      services.AddScoped<IAcademyConversionProjectRepository, AcademyConversionProjectRepository>();
      services.AddScoped<IAcademyConversionAdvisoryBoardDecisionRepository, AcademyConversionAdvisoryBoardDecisionRepository>();
      services.AddScoped<IHttpClientService, HttpClientService>();
      services.Decorate<IAcademyConversionProjectRepository, AcademyConversionProjectItemsCacheDecorator>();
      services.AddScoped<ApplicationRepository>();
      services.AddSingleton<IAuthorizationHandler, HeaderRequirementHandler>();
      services.AddSingleton<IAuthorizationHandler, ClaimsRequirementHandler>();
      services.AddScoped<IUserRepository, UserRepository>();
      services.AddScoped<IGraphClientFactory, GraphClientFactory>();
      services.AddScoped<IGraphUserService, GraphUserService>();
      services.AddScoped<IDfeHttpClientFactory, DfeHttpClientFactory>();
      services.AddScoped<ICorrelationContext, CorrelationContext>();
      services.AddTransient<ITaskListService, TaskListService>();
      services.AddSingleton<PerformanceDataChannel>();

      services.Configure<SharePointOptions>(Configuration.GetSection("Sharepoint"));
      var sharepointOptions = Configuration.GetSection("Sharepoint").Get<SharePointOptions>();

      Links.InializeProjectDocumentsEnabled(sharepointOptions.Enabled);

      // Initialize the TransfersUrl
      var serviceLinkOptions = Configuration.GetSection("ServiceLink").Get<ServiceLinkOptions>();

      Links.InitializeTransfersUrl(serviceLinkOptions.TransfersUrl);

      // use this to section off the transfers specific dependencies
      services.AddTransfersApplicationServices();

      services.AddExternalApplicationsApiClient<IApplicationsClient, ApplicationsClient>(Configuration);

      string significantChangeSubscriptionName = Configuration["ServiceBusSubscription:SignificantChangeApplicationSubmitted"];
      bool enableSignificantChangeSubscriber = Configuration.GetValue("ServiceBusSubscription:EnableSignificantChangeApplicationSubmittedSubscriber", true);

      if (string.IsNullOrWhiteSpace(significantChangeSubscriptionName))
      {
         significantChangeSubscriptionName = "prepare-significant-change-application-submitted";
      }

      // Add MassTransit / Subscribe to Transfer-Application-Submitted 
      services.AddDfEMassTransit(
         Configuration,
         configureConsumers: x =>
         {
            x.AddConsumer<TransferApplicationSubmittedConsumer>();

            if (enableSignificantChangeSubscriber)
            {
               x.AddConsumer<SignificantChangeApplicationSubmittedConsumer>();
            }
         },
         configureBus: (context, cfg) =>
         {
            // Configure topic names for message types
            cfg.Message<TransferApplicationSubmittedEvent>(m => m.SetEntityName(TopicNames.TransferApplicationSubmitted));
            if (enableSignificantChangeSubscriber)
            {
               cfg.Message<SchemaEventEnvelope>(m => m.SetEntityName("significant-change-application-submitted"));
            }

            cfg.UseJsonSerializer();
         },
         configureAzureServiceBus: (context, cfg) =>
         {
            cfg.UseJsonSerializer();
            // Azure Service Bus specific configuration
            cfg.SubscriptionEndpoint<TransferApplicationSubmittedEvent>("prepare-transfer-application-submitted", e =>
            {
               e.UseMessageRetry(r =>
               {
                  r.Handle<MessageNotForThisInstanceException>();
                  r.Immediate(10);

                  r.Ignore<MessageNotForThisInstanceException>();
                  r.Interval(3, TimeSpan.FromSeconds(5)); // 3 retries, 5 seconds apart for real erros
               });

               e.ConfigureConsumeTopology = false;
               e.ConfigureConsumer<TransferApplicationSubmittedConsumer>(context);
            });

            if (enableSignificantChangeSubscriber)
            {
               cfg.SubscriptionEndpoint<SchemaEventEnvelope>(significantChangeSubscriptionName, e =>
               {
                  e.ConfigureConsumeTopology = false;
                  e.ConfigureConsumer<SignificantChangeApplicationSubmittedConsumer>(context);
               });
            }
         });
   }

   public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILogger<Startup> logger)
   {
      // Ensure we do not lose X-Forwarded-* Headers when behind a Proxy
      var forwardOptions = new ForwardedHeadersOptions
      {
         ForwardedHeaders = ForwardedHeaders.All,
         RequireHeaderSymmetry = false
      };
      forwardOptions.KnownIPNetworks.Clear();
      forwardOptions.KnownProxies.Clear();
      app.UseForwardedHeaders(forwardOptions);

      if (env.IsDevelopment())
      {
         app.UseDeveloperExceptionPage();
      }
      else
      {
         app.UseExceptionHandler("/Errors");
      }

      app.UseSecurityHeaders(SecurityHeadersDefinitions.GetHeaderPolicyCollection(env.IsDevelopment()));
      app.UseHsts();

      app.UseCookiePolicy(new CookiePolicyOptions { Secure = CookieSecurePolicy.Always, HttpOnly = HttpOnlyPolicy.Always });

      app.UseStatusCodePagesWithReExecute("/Errors", "?statusCode={0}");

      app.UseHttpsRedirection();
      app.UseHealthChecks("/health");

      app.UseStaticFiles();
      app.UseRouting();

      bool showSignificantChangesNavigationItem = Configuration.GetValue<bool>("FeatureManagement:ShowSignificantChangesNavigationItem");
      if (!showSignificantChangesNavigationItem)
      {
         app.Use(async (context, next) =>
         {
            if (context.Request.Path.StartsWithSegments("/significant-change"))
            {
               context.Features.Get<IStatusCodePagesFeature>()?.Enabled = false;
               context.Response.StatusCode = StatusCodes.Status404NotFound;
               return;
            }

            await next();
         });
      }

      app.UseSession();
      app.UseAuthentication();
      app.UseAuthorization();
      app.UseMiddleware<CorrelationIdMiddleware>();
      app.UseMiddleware<CapabilitiyMiddleware>();

      app.UseEndpoints(endpoints =>
      {
         endpoints.MapGet("/", context =>
         {
            context.Response.Redirect("project-list", false);
            return Task.CompletedTask;
         });
         endpoints.MapRazorPages();
         endpoints.MapControllerRoute("default", "{controller}/{action}/");
      });
   }

   /// <summary>
   ///    Builds Authorization policy
   ///    Ensure authenticated user and restrict roles if they are provided in configuration
   /// </summary>
   /// <returns>AuthorizationPolicyBuilder</returns>
   private AuthorizationPolicyBuilder SetupAuthorizationPolicyBuilder()
   {
      AuthorizationPolicyBuilder policyBuilder = new();
      policyBuilder.RequireAuthenticatedUser();

      string allowedRoles = Configuration.GetSection("AzureAd")["AllowedRoles"];
      if (string.IsNullOrWhiteSpace(allowedRoles) is false)
      {
         policyBuilder.RequireClaim(ClaimTypes.Role, allowedRoles.Split(','));
      }

      return policyBuilder;
   }
}
