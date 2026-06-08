using Serilog;
using System.IO;

namespace SmsTask.WPF.Utilities
{
    /// <summary>
    /// Configures the Serilog logger for the application.
    /// </summary>
    public static class Logger
    {
        /// <summary>
        /// Configures and initializes the Serilog logger.
        /// </summary>
        /// <returns>Configured ILogger instance.</returns>
        public static ILogger ConfigureLogger()
        {
            var logDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SmsTask"
            );

            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            var logFilePath = Path.Combine(
                logDirectory,
                $"test-sms-wpf-app-{DateTime.Now:yyyyMMdd}.log"
            );

            return new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.File(
                    logFilePath,
                    outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                )
                .CreateLogger();
        }
    }
}
