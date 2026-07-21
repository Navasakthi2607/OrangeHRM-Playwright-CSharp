using NUnit.Framework;
using PlaywrightCSharp.Base;
using PlaywrightCSharp.Config;
using PlaywrightCSharp.Pages;
using PlaywrightCSharp.Utilities;

namespace PlaywrightCSharp.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        public async Task VerifyLogin()
        {
            LoginPage loginPage = new LoginPage(Page);

            await loginPage.NavigateToLoginPage();

            var loginData = TestDataReader.GetLoginData("ValidUser");

            await loginPage.Login(
                loginData.Username,
                loginData.Password);
                Console.WriteLine($"Username: {loginData.Username}");
Console.WriteLine($"Password: {loginData.Password}");

            DashboardPage dashboardPage = new DashboardPage(Page);

            Assert.That(await dashboardPage.IsDashboardDisplayed(), Is.True);
        }
    }
}