using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Talabat.Extensions
{
    public static class ConfigurationExtensions
    {
        public static IConfigurationBuilder AddAppConfigurations(
            this IConfigurationBuilder builder,
            IHostEnvironment env)
        {
            builder
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
                .AddEnvironmentVariables();

#if DEBUG
            builder.AddUserSecrets<Program>(optional: true);
#endif

            return builder;
        }
    }
}
