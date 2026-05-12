using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

public class ApiDeleteTest
{
    [Test]
    public async Task DeleteUser()
    {
        using var playwright = await Playwright.CreateAsync();

        var requestContext = await playwright.APIRequest.NewContextAsync();

        var response = await requestContext.DeleteAsync(
            "https://jsonplaceholder.typicode.com/posts/1"
        );

        Console.WriteLine("Status Code: " + response.Status);

        Assert.That(response.Status, Is.EqualTo(200));

        Console.WriteLine("DELETE API executed successfully");
    }
}