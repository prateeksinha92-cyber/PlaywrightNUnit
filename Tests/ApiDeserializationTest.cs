using Microsoft.Playwright;
using Newtonsoft.Json;
using NUnit.Framework;
using PlaywrightNUnit.Models;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

public class ApiDeserializationTest
{
    [Test]
    public async Task DeserializeResponse()
    {
        using var playwright = await Playwright.CreateAsync();

        var requestContext = await playwright.APIRequest.NewContextAsync();

        var response = await requestContext.GetAsync(
            "https://jsonplaceholder.typicode.com/posts/1"
        );

        string responseBody = await response.TextAsync();

        // Convert JSON to C# object
        PostResponse post =
            JsonConvert.DeserializeObject<PostResponse>(responseBody);

        Console.WriteLine($"Title: {post.title}");

        Assert.That(post.id, Is.EqualTo(1));

        Console.WriteLine("Deserialization successful");
    }
}