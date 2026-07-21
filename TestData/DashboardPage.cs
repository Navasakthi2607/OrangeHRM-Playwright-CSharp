using Microsoft.Playwright;
using PlaywrightCSharp.Base;

namespace PlaywrightCSharp.Pages
{
    public class DashboardPage : BasePage
    {

        public DashboardPage(IPage page) :base(page)
        {
           
        }

        private ILocator DashboardHeader => page.Locator("h6");

public async Task<bool> IsDashboardDisplayed()
{
    await DashboardHeader.WaitForAsync();
    return await DashboardHeader.IsVisibleAsync();
}
    }
}