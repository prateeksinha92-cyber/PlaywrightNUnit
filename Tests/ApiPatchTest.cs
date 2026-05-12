using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

public class ApiPatchTest
{
    [Test]
    public async Task PatchUser()
    {
        using var playwright = await Playwright.CreateAsync();

        var requestContext = await playwright.APIRequest.NewContextAsync();

        var response = await requestContext.PatchAsync(
            "https://jsonplaceholder.typicode.com/posts/1",
            new()
            {
                DataObject = new
                {
                    title = "Patched Title"
                }
            });

        string responseBody = await response.TextAsync();

        Console.WriteLine(responseBody);

        Assert.That(response.Status, Is.EqualTo(200));

        Console.WriteLine("PATCH API executed successfully");
    }
}