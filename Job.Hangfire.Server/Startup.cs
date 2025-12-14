using Core.Sites.Libraries.Helpers;
using Hangfire;
using Microsoft.Owin;
using Owin;
using System;

[assembly: OwinStartup(typeof(Job.Hangfire.Server.Startup))]

namespace Job.Hangfire.Server
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=316888

            app.UseHangfireDashboard(string.Empty);

            app.UseHangfireServer(new BackgroundJobServerOptions
            {
                Queues = new[] {
                    JobQueueName.Default,
                    JobQueueName.DomainEvent,
                },
                TaskScheduler = null,
                SchedulePollingInterval = TimeSpan.FromSeconds(1)
            });
        }
    }
}
