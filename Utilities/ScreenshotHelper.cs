using Microsoft.Playwright;
using System.IO;

namespace PlaywrightCSharp.Utilities
{
    public class ScreenshotHelper
    {
        public static async Task CaptureScreenshot(IPage page, string fileName)
        {
            Directory.CreateDirectory("Screenshots");

            string path = Path.Combine("Screenshots", $"{fileName}.png");

            TestContext.Progress.WriteLine($"Saving Screenshot: {path}");

            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = path
            });
        }
    }
}