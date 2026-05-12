using Microsoft.Playwright;
using NUnit.Framework;
using System.Diagnostics;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

public class ApiResponseTimeTest
{
    [Test]
    public async Task ValidateResponseTime()
    {
        using var playwright = await Playwright.CreateAsync();

        var requestContext = await playwright.APIRequest.NewContextAsync();

        // Start timer
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        var response = await requestContext.GetAsync(
            "https://jsonplaceholder.typicode.com/posts/1"
        );

        // Stop timer
        stopwatch.Stop();

        long responseTime = stopwatch.ElapsedMilliseconds;

        Console.WriteLine($"Response Time: {responseTime} ms");

        // Status validation
        Assert.That(response.Status, Is.EqualTo(200));

        // Response time validation
        Assert.That(responseTime, Is.LessThan(3000));

        Console.WriteLine("Response time validated successfully");
    }
}