using Microsoft.Playwright;
using PlaywrightCSharp.Config;

namespace PlaywrightCSharp.Pages
{
    public class LoginPage
    {
        private readonly IPage page;

        public LoginPage(IPage page)
        {
            this.page = page;
        }

        // Locators
        private ILocator Username => page.Locator("input[name='username']");
        private ILocator Password => page.Locator("input[name='password']");
        private ILocator LoginButton => page.Locator("button[type='submit']");

        // Methods
        public async Task NavigateToLoginPage()
        {
           await page.GotoAsync(ConfigReader.ApplicationUrl);
        }

        public async Task Login(string username, string password)
        {
            await Username.FillAsync(username);
            await Password.FillAsync(password);
            await LoginButton.ClickAsync();
        }
    }
}