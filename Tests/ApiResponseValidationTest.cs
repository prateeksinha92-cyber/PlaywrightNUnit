using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

public class ApiResponseValidationTest
{
    [Test]
    public async Task ValidateUserResponse()
    {
        using var playwright = await Playwright.CreateAsync();

        var requestContext = await playwright.APIRequest.NewContextAsync();

        var response = await requestContext.GetAsync(
            "https://jsonplaceholder.typicode.com/posts/1"
        );

        // Status Code Validation
        Assert.That(response.Status, Is.EqualTo(200));

        // Convert response to string
        string responseBody = await response.TextAsync();

        Console.WriteLine(responseBody);

        // Parse JSON
        JObject json = JObject.Parse(responseBody);

        // Validate fields
        Assert.That(json["id"]?.ToString(), Is.EqualTo("1"));
        Assert.That(json["userId"]?.ToString(), Is.EqualTo("1"));

        Console.WriteLine("JSON Validation Successful");
    }
}