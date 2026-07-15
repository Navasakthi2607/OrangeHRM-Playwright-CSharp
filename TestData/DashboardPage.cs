using Microsoft.Playwright;

namespace PlaywrightCSharp.Pages
{
    public class DashboardPage
    {
        private readonly IPage page;

        public DashboardPage(IPage page)
        {
            this.page = page;
        }

        private ILocator DashboardHeader => page.Locator("h6");

        public async Task<bool> IsDashboardDisplayed()
        {
            return await DashboardHeader.IsVisibleAsync();
        }
    }
}