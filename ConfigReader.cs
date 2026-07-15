using Microsoft.Extensions.Configuration;

namespace PlaywrightCSharp.Config
{
    public static class ConfigReader
    {
        private static IConfigurationRoot configuration;

        static ConfigReader()
        {
            configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();
        }

        public static string ApplicationUrl => configuration["ApplicationUrl"];
        public static string Username => configuration["Username"];
        public static string Password => configuration["Password"];
        public static bool Headless => bool.Parse(configuration["Headless"]);
        public static string Browser => configuration["Browser"];
    }
}