using NUnit.Framework;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace PlaywrightNUnit;

public class SampleTest   // rename karo
{
    [Test]
    public async Task OpenGoogle()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() 
        { 
            Headless = false 
        });

        var page = await browser.NewPageAsync();
        await page.GotoAsync("https://www.google.com");

        Console.WriteLine("Browser Opened Successfully");

        await browser.CloseAsync();
    }
}