using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ApexAlliance.DBs;
using ApexAlliance.API.Middleware;

namespace ApexAlliance.API
{
    public class Startup
    {
        readonly string MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<AmazonReviewsDb>(_ => new AmazonReviewsDb(Configuration["ConnectionStrings:AmazonReviewsDbConnection"]));
            services.AddTransient<BizrepDb>(_ => new BizrepDb(Configuration["ConnectionStrings:BizrepDbConnection"]));
            services.AddTransient<TccDb>(_ => new TccDb(Configuration["ConnectionStrings:TccDbConnection"]));
            services.AddTransient<HeliumTenDb>(_ => new HeliumTenDb(Configuration["ConnectionStrings:Helium10DbConnection"]));
            services.AddTransient<ReferenceDb>(_ => new ReferenceDb(Configuration["ConnectionStrings:ReferenceDbConnection"]));
            services.AddTransient<ScaleInsightsDb>(_ => new ScaleInsightsDb(Configuration["ConnectionStrings:ScaleInsightsDbConnection"]));
            services.AddTransient<EcomAnalyticsDb>(_ => new EcomAnalyticsDb(Configuration["ConnectionStrings:EcomAnalyticsDbConnection"]));
            services.AddTransient<SellerboardDb>(_ => new SellerboardDb(Configuration["ConnectionStrings:SellerboardDbConnection"]));
            services.AddTransient<ApiErrorsDb>(_ => new ApiErrorsDb(Configuration["ConnectionStrings:ApiErrorsDbConnection"]));
            services.AddTransient<DataRovaDb>(_ => new DataRovaDb(Configuration["ConnectionStrings:DataRovaDbConnection"]));

            services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                                  builder =>
                                  {
                                      builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                                  });
            });

            services.AddControllers();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.ConfigureExceptionHandler();

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors(MyAllowSpecificOrigins);

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
