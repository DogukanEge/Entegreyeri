using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using PazaryeriEntegrasyon.WebApplication.Services;
using Korgun;
using TrendyolClient.Api;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using PazaryeriEntegrasyon.WebApplication.Data.Settings;
using PazaryeriEntegrasyon.WebApplication.BackgroundWorkers;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;
using PazaryeriEntegrasyon.WebApplication.Factory;
using PazaryeriEntegrasyon.WebApplication.Cache;
using HBClient.Api;
using PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada;
using Coravel;
using PazaryeriEntegrasyon.WebApplication.Services.Integration;
using PazaryeriEntegrasyon.WebApplication.Areas.Identity;
using PazaryeriEntegrasyon.WebApplication.Areas;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Util;
using PazaryeriEntegrasyon.WebApplication.Services.Messages;

namespace PazaryeriEntegrasyon.WebApplication
{
    public class Startup
    {
        public IHostingEnvironment HostingEnvironment { get; private set; }

        public Startup(IConfiguration configuration, IHostingEnvironment env)
        {
            Configuration = configuration;
            HostingEnvironment = env;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("DefaultConnection")));

            //services.AddDefaultIdentity<IdentityUser>()
            //    .AddDefaultUI(UIFramework.Bootstrap4)
            //    .AddEntityFrameworkStores<ApplicationDbContext>();


            services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultUI(UIFramework.Bootstrap4)
                .AddDefaultTokenProviders();



            //Password settings
            services.Configure<IdentityOptions>(options =>
            {
                options.Lockout.AllowedForNewUsers = true;
                options.Password.RequiredLength = 5;
                options.Password.RequiredUniqueChars = 0;
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
            });

            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.Name = "EntegreYeri.User";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.LogoutPath = "/Identity/Account/Logout";
                options.LoginPath = "/Identity/Account/Login";
            });

            services
                .AddAuthentication()
                .AddCookie();

            services.Configure<CookieTempDataProviderOptions>(options => {
                options.Cookie.IsEssential = true;
            });

            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_2);

            services.AddMemoryCache();

            //Settings
            services.Configure<ApplicationURL>(Configuration.GetSection("ApplicationURL"));

            services.AddHttpContextAccessor();

            //Dependency Injection
            services.AddTransient(typeof(IRepository<>), typeof(EfRepository<>));
            services.AddTransient<IColumnMappingService, ColumnMappingService>();
            services.AddTransient<IBrandService, BrandService>();
            services.AddTransient<ITrendyolBrandService, TrendyolBrandService>();
            services.AddTransient<ITrendyolMappingServices, TrendyolMappingServices>();
            services.AddTransient<ICategoryService, CategoryService>();
            services.AddTransient<ITrendyolCategoryService, TrendyolCategoryService>();
            services.AddTransient<IProductService, ProductService>();
            services.AddTransient(typeof(IConfigurationService<>), typeof(ConfigurationService<>));
            services.AddTransient<ITrendyolShippingService, TrendyolShippingService>();
            services.AddTransient<ITrendyolOrderService, TrendyolOrderService>();
            services.AddTransient<ICustomerService, CustomerService>();
            services.AddTransient<IYellowListService, YellowListService>();
            services.AddTransient<IOrderService, OrderService>();
            services.AddTransient<IRunTimeInfoService, RunTimeInfoService>();
            services.AddTransient<IKorgunService, KorgunService>();
            services.AddTransient<IProductPriceCalculationService, ProductPriceCalculationService>();
            services.AddTransient<ITrendyolProductService, TrendyolProductService>();
            services.AddTransient<ISQLErorrLogging, SQLErorrLogging>();
            services.AddTransient<IMarketplaceRequestHistoryService, MarketplaceRequestHistoryService>();
            services.AddTransient<IUpdateQueueService, UpdateQueueService>();
            services.AddTransient<KorgunEntegrasyonFactory, KorgunEntegrasyonFactory>();
            services.AddTransient<ITrendyolCacheManager, TrendyolCacheManager>();
            services.AddTransient<IIntegrationInfoService, IntegrationInfoService>();
            services.AddTransient<IMemoryCacheManager, MemoryCacheManaer>();
            services.AddTransient<IHepsiburadaCategoryService, HepsiburadaCategoryService>();
            services.AddTransient<IHepsiburadaMappingService, HepsiburadaMappingService>();
            services.AddTransient<IHepsiburadaOrderService, HepsiburadaOrderService>();
            services.AddTransient<IHepsiburadaProductService, HepsiburadaProductService>();
            services.AddTransient<IPriceAdjustmentService, PriceAdjustmentService>();
            services.AddTransient<IHepsiburadaIntegrationService, HepsiburadaIntegrationService>();
            services.AddTransient<IProductIntegrationService, ProductIntegrationService>();
            services.AddTransient<ITrendyolIntegrationService, TrendyolIntegrationService>();
            services.AddTransient<IKorgunIntegrationService, KorgunIntegrationService>();
            services.AddTransient<IIntegrationService, IntegrationService>();
            services.AddTransient<IActiveMarketplaceService, ActiveMarketplaceService>();
            services.AddTransient<ITaskHistoryService, TaskHistoryService>();
            services.AddTransient<IMaskedBarcodeService, MaskedBarcodeService>();
            services.AddTransient<IPublishedProductService, PublishedProductService>();
            services.AddTransient<TrendyolHelper>();
            services.AddTransient<IProductBasedCategoryMappingService, ProductBasedCategoryMappingService>();
            services.AddTransient<IMarketplaceSKUService, MarketplaceSKUService>();
            services.AddTransient<IMarketplaceGeneralMappingService, MarketplaceGeneralMappingService>();
            services.AddTransient<IBrandPriceAdjustmentService, BrandPriceAdjustmentService>();
            services.AddTransient<IPassiveProductService, PassiveProductService>();
            services.AddTransient<INotificationService, NotificationService>();

            //Korgun
            //services.AddTransient<IKorgunEntegrasyon, KorgunEntegrasyon>();
            //Trendyol
            services.AddTransient<IBrandControllerApi, BrandControllerApi>();
            services.AddTransient<IProductCategoryControllerApi, ProductCategoryControllerApi>();
            services.AddTransient<IShipmentProviderControllerApi, ShipmentProviderControllerApi>();
            services.AddTransient<IShipmentPackageControllerApi, ShipmentPackageControllerApi>();
            services.AddTransient<IProductV2ControllerApi, ProductV2ControllerApi>();
            services.AddTransient<IProductControllerApi, ProductControllerApi>();

            //Hepsiburada
            services.AddTransient<CatalogController, CatalogController>();
            services.AddTransient<ListingController, ListingController>();
            services.AddTransient<OrderController, OrderController>();

            services.AddHostedService<KeepAlive>();
            //services.AddHostedService<IntegrationScheduler>();
            //services.AddHostedService<TrendyolProductScheduler>();


            services.AddTransient<ClearMarketplaceHistoryTask>();
            services.AddTransient<ClearIntegrationInfoTask>();
            services.AddTransient<ClearTaskHistoryTask>();
            services.AddTransient<ImportNewProductsTask>();
            services.AddTransient<CoreMarketplaceTask>();
            services.AddTransient<ClearErrorLogsTask>();
            services.AddScheduler();
        }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IHostingEnvironment env, RoleManager<ApplicationRole> roleManager)
        {
            var provider = app.ApplicationServices;

            provider.UseScheduler(scheduler =>
            scheduler
                .Schedule<CoreMarketplaceTask>()
                .EveryMinute()
                .PreventOverlapping("CoreMarketplaceTask")
            );

            provider.UseScheduler(scheduler =>
            scheduler
                .Schedule<ImportNewProductsTask>()
                .HourlyAt(30)
                .PreventOverlapping("ImportNewProductsTask")
            );

            provider.UseScheduler(scheduler =>
            scheduler
                .Schedule<ClearMarketplaceHistoryTask>()
                .Daily()
                .PreventOverlapping("ClearMarketplaceHistoryTask")
            );

            provider.UseScheduler(scheduler =>
            scheduler
                .Schedule<ClearIntegrationInfoTask>()
                .Daily()
                .PreventOverlapping("ClearIntegrationInfoTask")
            );

            provider.UseScheduler(scheduler =>
            scheduler
                .Schedule<ClearTaskHistoryTask>()
                .Daily()
                .PreventOverlapping("ClearTaskHistoryTask")
            );

            provider.UseScheduler(scheduler =>
            scheduler
                .Schedule<ClearErrorLogsTask>()
                .Daily()
                .PreventOverlapping("ClearErrorLogsTask")
            );


            if (!env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseDatabaseErrorPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }



            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();

            app.UseAuthentication();


            using (var serviceScope = app.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope())
            {
                var dbContext = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                dbContext.Database.Migrate();
            }

            var roleInit = new InitRoles(roleManager);
            roleInit.Invoke();


            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}");

                routes.MapRoute(
                    name: Roles.Admin,
                    template: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                routes.MapRoute(
                    name: Roles.Trendyol,
                    template: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                routes.MapRoute(
                    name: Roles.Hepsiburada,
                    template: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            });
        }
    }
}
