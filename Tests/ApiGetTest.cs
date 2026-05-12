using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

public class ApiGetTest
{
    [Test]
    public async Task GetUsers()
    {
        using var playwright = await Playwright.CreateAsync();

        var requestContext = await playwright.APIRequest.NewContextAsync(new()
        {
            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                { "x-api-key", "free_user_3D0180HhV6ftFLjeDJpcTLFyn5U" }
            }
        });

        var response = await requestContext.GetAsync(
            "https://reqres.in/api/users?page=2"
        );

        Console.WriteLine(await response.TextAsync());

        Assert.That(response.Status, Is.EqualTo(200));
    }
}