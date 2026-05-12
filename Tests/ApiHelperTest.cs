using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightNUnit.Utils;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

public class ApiHelperTest
{
    [Test]
    public async Task GetPostsUsingHelper()
    {
        using var playwright = await Playwright.CreateAsync();

        var requestContext = await playwright.APIRequest.NewContextAsync();

        // Create helper object
        ApiHelper apiHelper = new ApiHelper(requestContext);

        // Call GET method
        var response = await apiHelper.GetRequest(
            "https://jsonplaceholder.typicode.com/posts/1"
        );

        string body = await response.TextAsync();

        Console.WriteLine(body);

        Assert.That(response.Status, Is.EqualTo(200));

        Console.WriteLine("API Helper executed successfully");
    }
}