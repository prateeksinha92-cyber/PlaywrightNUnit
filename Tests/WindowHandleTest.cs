using NUnit.Framework;
using PlaywrightNUnit.Utils;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Tests;

[NonParallelizable]
public class WindowHandleTest : BaseTest
{
    [Test]
    public async Task HandleNewWindow()
    {
        await page.GotoAsync("https://the-internet.herokuapp.com/windows");

        var newPageTask = context.WaitForPageAsync();

        await page.ClickAsync("text=Click Here");

        var newPage = await newPageTask;

        await newPage.WaitForLoadStateAsync();

        string title = await newPage.TitleAsync();

        Console.WriteLine("New Page Title: " + title);

        Assert.That(title, Is.EqualTo("New Window"));
    }
}