using Microsoft.Playwright;
using PlaywrightCSharp.Config;
using PlaywrightCSharp.Base;

namespace PlaywrightCSharp.Pages
{
    public class LoginPage : BasePage
    {

        public LoginPage(IPage page) : base(page)
        {
            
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
    await Fill(Username, username);
    await Fill(Password, password);

    await LoginButton.ClickAsync();

    await page.WaitForURLAsync("**/dashboard/index");
}
    }
}