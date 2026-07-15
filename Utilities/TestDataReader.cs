using System.Text.Json;
using PlaywrightCSharp.TestData;

namespace PlaywrightCSharp.Utilities
{
    public class TestDataReader
    {
      public static LoginData GetLoginData(string userType)
{
    string json = File.ReadAllText("TestData/LoginData.json");

    var users = JsonSerializer.Deserialize<Dictionary<string, LoginData>>(json);

    return users[userType];
}
    }
}