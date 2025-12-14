using Autofac;
using Autofac.Extensions.DependencyInjection;
using Core.Business;
using Core.Sites.Libraries.Helpers;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Owin.Hosting;
using Serilog;
using System;
using System.IO;

namespace Job.Hangfire.Server
{
    public class AppStart : IDisposable
    {
        protected IDisposable _webApp;
        private readonly ILogger _logger;
        public AppStart(ILogger logger) => _logger = logger;        

        public PlayHelper PlayHelper { set; get; }

        public void Dispose()
        {
            _webApp?.Dispose();
            Log.Information("Job Hangfire Service stoped");
        }
        public void Run()
        {            
            GlobalConfiguration.Configuration.UseSqlServerStorage(MainDb.ConnectionStringConfig);

            var serviceProvider = new ServiceCollection();
            ConfigureDIServices(serviceProvider);
            var builder = new ContainerBuilder();
            builder.Populate(serviceProvider);
            var container = builder.Build();
            GlobalConfiguration.Configuration.UseAutofacActivator(container);
            GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute { Attempts = PlayHelper.JobAutomaticRetry });

            _webApp = WebApp.Start<Startup>(PlayHelper.JobDashboardUrl);
            StartService();
        }
        private void StartService()
        {
            //var jobHepler = new HangfireJobHelper();
            //jobHepler.Enqueue<IDemoJob>(x => x.Run(Guid.NewGuid()), "default");            
            //jobHepler.Enqueue<ISendEmailJob>(x => x.Run(Guid.NewGuid(), "acb@un-available.net", "abc", "xyz", new List<string> { }), JobQueueName.Default);
        }
        private void ConfigureDIServices(IServiceCollection services)
        {
            services.AddLogging(r => r.AddSerilog(_logger));
            #region Helpers
            services.AddScoped<HangfireJobHelper>();
            #endregion
            
            //services.AddScoped<UpdateStatusFabricRelationReportJob>();
        }
    }

    public class PlayHelper
    {
        public int JobAutomaticRetry { set; get; }
        public string JobDashboardUrl { set; get; }

        private AppStart appStart = null;

        public void Play() 
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile($"{AppDomain.CurrentDomain.BaseDirectory}\\appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

            appStart = new AppStart(Log.Logger) { PlayHelper = this };            
            appStart.Run();
        }

        public void Stop() => appStart?.Dispose();
    }
}