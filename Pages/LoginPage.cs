using Microsoft.Playwright;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Pages;

public class LoginPage
{
    private readonly IPage page;

    public LoginPage(IPage page)
    {
        this.page = page;
    }

    public async Task Navigate()
{
    await page.GotoAsync("https://the-internet.herokuapp.com/login");
}

public async Task Login(string username, string password)
{
    await page.FillAsync("#username", username);
    await page.FillAsync("#password", password);
    await page.ClickAsync("button[type='submit']");
    await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
}
}