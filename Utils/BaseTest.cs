using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;
using AventStack.ExtentReports;

namespace PlaywrightNUnit.Utils;

public class BaseTest
{
    protected IPage page = null!;
    protected IBrowserContext context = null!;

    private IBrowser browser = null!;
    private IPlaywright playwright = null!;

    protected ExtentTest test = null!;

    [OneTimeSetUp]
    public void StartReport()
    {
        ExtentReportManager.GetReport();
    }

    [SetUp]
    public async Task Setup()
    {
        test = ExtentReportManager
            .GetReport()
            .CreateTest(TestContext.CurrentContext.Test.Name);

        playwright = await Playwright.CreateAsync();

        browser = await playwright.Chromium.LaunchAsync(new()
        {
            Headless = false
        });

        context = await browser.NewContextAsync();

        page = await context.NewPageAsync();

        Console.WriteLine("Browser Opened Successfully");
    }

    [TearDown]
    public async Task TearDown()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status
                == NUnit.Framework.Interfaces.TestStatus.Passed)
            {
                test.Pass("Test Passed");
            }
            else
            {
                test.Fail("Test Failed");

                string screenshotDir = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "Screenshots"
                );

                if (!Directory.Exists(screenshotDir))
                {
                    Directory.CreateDirectory(screenshotDir);
                }

                string screenshotPath = Path.Combine(
                    screenshotDir,
                    $"failure-{DateTime.Now.Ticks}.png"
                );

                await page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = screenshotPath
                });

                test.AddScreenCaptureFromPath(screenshotPath);

                Console.WriteLine("Screenshot saved");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Screenshot failed: " + ex.Message);
        }

        if (browser != null)
            await browser.CloseAsync();

        playwright?.Dispose();
    }

    [OneTimeTearDown]
    public void EndReport()
    {
        ExtentReportManager.FlushReport();
    }
}