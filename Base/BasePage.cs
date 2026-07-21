using Microsoft.Playwright;

namespace PlaywrightCSharp.Base
{
    public class BasePage
    {
        protected readonly IPage page;

        public BasePage(IPage page)
        {
            this.page = page;
        }

        public async Task Click(ILocator locator)
        {
             Console.WriteLine(page.Url);
    await locator.ClickAsync();
        }
        public async Task Fill(ILocator locator, string text)
        {
            await locator.FillAsync(text);
        }
        public async Task<bool> IsVisible(ILocator locator)
{
    return await locator.IsVisibleAsync();
}
    }
}