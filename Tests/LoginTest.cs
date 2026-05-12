// using NUnit.Framework;
// using Microsoft.Playwright;
// using PlaywrightNUnit.Pages;
// using PlaywrightNUnit.Utils;
// using System.Threading.Tasks;

// [assembly: Parallelizable(ParallelScope.All)]
// [assembly: LevelOfParallelism(3)]

// namespace PlaywrightNUnit.Tests;

// public class LoginTest : BaseTest
// {
//     [Test]
// [TestCase("tomsmith", "SuperSecretPassword!", true)]
// [TestCase("wronguser", "wrongpass", false)]
// public async Task LoginTestCases(string username, string password, bool isValid)
// {
//     await page.GotoAsync("https://the-internet.herokuapp.com/login");

//     await page.FillAsync("#username", username);
//     await page.FillAsync("#password", password);
//     await page.ClickAsync("button[type='submit']");

//     await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

//     // ✅ DEFINE LOCATORS
//     var successMessage = page.Locator(".flash.success");
//     var errorMessage = page.Locator(".flash.error");

//     if (isValid)
//     {
//         await successMessage.WaitForAsync();
//         Assert.That(await successMessage.IsVisibleAsync(), Is.True);
//     }
//     else
//     {
//         await errorMessage.WaitForAsync();
//         Assert.That(await errorMessage.IsVisibleAsync(), Is.True);
//     }

//     Console.WriteLine($"Test executed for: {username}");
// }
// }


using NUnit.Framework;
using Microsoft.Playwright;
using Newtonsoft.Json;
using PlaywrightNUnit.Models;
using PlaywrightNUnit.Utils;

namespace PlaywrightNUnit.Tests;

public class LoginTest : BaseTest
{
    public static IEnumerable<UserData> GetTestData()
    {
        var json = File.ReadAllText("TestData/users.json");

        return JsonConvert.DeserializeObject<List<UserData>>(json);
    }

    [Test, TestCaseSource(nameof(GetTestData))]
    public async Task LoginTestCases(UserData user)
    {
        await page.GotoAsync("https://the-internet.herokuapp.com/login");

        await page.FillAsync("#username", user.Username);
        await page.FillAsync("#password", user.Password);

        await page.ClickAsync("button[type='submit']");

        var successMessage = page.Locator(".flash.success");
        var errorMessage = page.Locator(".flash.error");

        if (user.IsValid)
        {
            Assert.That(await successMessage.IsVisibleAsync(), Is.True);
        }
        else
        {
            Assert.That(await errorMessage.IsVisibleAsync(), Is.True);
        }

        Console.WriteLine($"Executed for: {user.Username}");
    }
}