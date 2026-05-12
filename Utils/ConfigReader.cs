using Microsoft.Extensions.Configuration;

namespace PlaywrightNUnit.Utils;

public class ConfigReader
{
    private static IConfigurationRoot configuration;

    static ConfigReader()
    {
        configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("Config/appsettings.json")
            .Build();
    }

    public static string GetValue(string key)
    {
        return configuration[key];
    }
}