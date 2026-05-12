using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

public class ApiPostTest
{
    [Test]
    public async Task CreateUser()
    {
        using var playwright = await Playwright.CreateAsync();

        var requestContext = await playwright.APIRequest.NewContextAsync(new()
        {
            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                { "x-api-key", "free_user_3DO18OHhV6ftFLjeDJpcTLFyn5U" }
            }
        });

        var response = await requestContext.PostAsync(
            "https://reqres.in/api/users",
            new()
            {
                DataObject = new
                {
                    name = "Prateek",
                    job = "QA Engineer"
                }
            });

        Console.WriteLine(await response.TextAsync());

        Assert.That(response.Status, Is.EqualTo(201));
    }
}