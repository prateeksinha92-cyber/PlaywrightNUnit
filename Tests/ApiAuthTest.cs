using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

public class ApiAuthTest
{
    [Test]
    public async Task AuthenticatedApiTest()
    {
        using var playwright = await Playwright.CreateAsync();

        // Add headers
        var requestContext = await playwright.APIRequest.NewContextAsync(
            new APIRequestNewContextOptions
            {
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    { "Authorization", "Bearer dummy_token_123" }
                }
            });

        var response = await requestContext.GetAsync(
            "https://jsonplaceholder.typicode.com/posts/1"
        );

        string body = await response.TextAsync();

        Console.WriteLine(body);

        Assert.That(response.Status, Is.EqualTo(200));

        Console.WriteLine("Authenticated API executed successfully");
    }
}