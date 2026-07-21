using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightCSharp.Config;

using NUnit.Framework.Interfaces;
using PlaywrightCSharp.Utilities;

namespace PlaywrightCSharp.Base
{
    public class BaseTest
    {
        protected IPlaywright Playwright;
        protected IBrowser Browser;
        protected IPage Page;

        [SetUp]
        public async Task Setup()
        {
            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();

            switch (ConfigReader.Browser.ToLower())
            {
                case "firefox":
                    Browser = await Playwright.Firefox.LaunchAsync(
                        new BrowserTypeLaunchOptions
                        {
                            Headless = ConfigReader.Headless
                        });
                    break;

                case "webkit":
                    Browser = await Playwright.Webkit.LaunchAsync(
                        new BrowserTypeLaunchOptions
                        {
                            Headless = ConfigReader.Headless
                        });
                    break;

                default:
                    Browser = await Playwright.Chromium.LaunchAsync(
                        new BrowserTypeLaunchOptions
                        {
                            Headless = ConfigReader.Headless
                        });
                    break;
            }
            Page = await Browser.NewPageAsync(new BrowserNewPageOptions
            {
                ViewportSize = new ViewportSize
                {
                    Width = 1920,
                    Height = 1080
                }
            });
Browser = await Playwright.Chromium.LaunchAsync(
    new BrowserTypeLaunchOptions
    {
        Headless = false,
        SlowMo = 500
    });
        }
        [TearDown]
        public async Task TearDown()
        {
            Assert.That(Page, Is.Not.Null, "Page is NULL");

            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                await ScreenshotHelper.CaptureScreenshot(
                    Page,
                    TestContext.CurrentContext.Test.Name
                );
            }

            if (Browser != null)
                await Browser.CloseAsync();

            Playwright?.Dispose();
        }
    }
}