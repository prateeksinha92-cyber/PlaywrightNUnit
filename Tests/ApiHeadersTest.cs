using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

public class ApiHeadersTest
{
    [Test]
    public async Task ValidateHeaders()
    {
        using var playwright = await Playwright.CreateAsync();

        var requestContext = await playwright.APIRequest.NewContextAsync();

        var response = await requestContext.GetAsync(
            "https://jsonplaceholder.typicode.com/posts/1"
        );

        // Get headers
        var headers = response.Headers;

        // Print content-type
        Console.WriteLine("Content-Type: " + headers["content-type"]);

        // Validation
        Assert.That(
            headers["content-type"],
            Does.Contain("application/json")
        );

        Console.WriteLine("Headers validated successfully");
    }
}