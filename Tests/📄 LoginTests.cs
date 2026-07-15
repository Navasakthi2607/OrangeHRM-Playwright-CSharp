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
                ConfigReader.Username,
                ConfigReader.Password);

            Assert.That(await Page.TitleAsync(), Does.Contain("OrangeHRM"));
               //Assert.Fail("Testing Screenshot");
        }
    }
}