using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightNUnit.Utils;

namespace PlaywrightNUnit.Tests;

public class DropdownTest : BaseTest
{
    [Test]
    public async Task SelectDropdownValue()
    {
        await page.GotoAsync("https://the-internet.herokuapp.com/dropdown");

        // Select by visible text
        await page.SelectOptionAsync("#dropdown", new SelectOptionValue
        {
            Label = "Option 1"
        });

        Console.WriteLine("Dropdown value selected");

        Assert.Pass();
    }
}