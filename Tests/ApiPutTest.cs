using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

public class ApiPutTest
{
    [Test]
    public async Task UpdateUser()
    {
        using var playwright = await Playwright.CreateAsync();

        var requestContext = await playwright.APIRequest.NewContextAsync();

        var response = await requestContext.PutAsync(
            "https://jsonplaceholder.typicode.com/posts/1",
            new()
            {
                DataObject = new
                {
                    id = 1,
                    title = "Updated Title",
                    body = "Updated Body",
                    userId = 1
                }
            });

        Console.WriteLine(await response.TextAsync());

        Assert.That(response.Status, Is.EqualTo(200));

        Console.WriteLine("PUT API executed successfully");
    }
}