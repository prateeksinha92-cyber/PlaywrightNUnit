using NUnit.Framework;
using PlaywrightNUnit.Utils;

namespace PlaywrightNUnit.Tests;

public class ConfigReaderTest
{
    [Test]
    public void ReadConfigValues()
    {
        string url = ConfigReader.GetValue("BaseUrl");

        Console.WriteLine($"Base URL: {url}");

        Assert.That(url, Is.Not.Null);

        Console.WriteLine("Config file read successfully");
    }
}