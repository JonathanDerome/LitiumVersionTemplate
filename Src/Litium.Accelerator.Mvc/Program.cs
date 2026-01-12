using System;
using Litium.Runtime;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Web;

namespace Litium.Accelerator.Mvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var logger = NLogBuilder
                .ConfigureNLog("nlog.config")
                .ConfigureLitiumNLog()
                .GetCurrentClassLogger();

            try
            {
                logger.Info("Application starting");
                CreateHostBuilder(args).Build().Run();
            }
            catch (Exception exception)
            {
                logger.Error(exception, "Stopped program because of exception");
                throw;
            }
            finally
            {
                // Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)
                NLog.LogManager.Shutdown();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            return Host.CreateDefaultBuilder(args)
                .ConfigureLogging((context, logging) =>
                {
                    logging.ClearProviders();
                    logging.AddLitiumNLog();

                    if (context.Configuration.IsOpenTelemetryEnabled()
                        && !context.Configuration.GetOpenTelemetryConfig().Logging.Disable.GetValueOrDefault())
                    {
                        logging.AddOpenTelemetry(builder =>
                        {
                            builder.IncludeFormattedMessage = true;
                            builder.IncludeScopes = true;
                        });
                    }
                })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                    webBuilder.ConfigureKestrel(options =>
                    {
                        // Do not add the Server HTTP header.
                        options.AddServerHeader = false;
                    });
                });
        }
    }
}
