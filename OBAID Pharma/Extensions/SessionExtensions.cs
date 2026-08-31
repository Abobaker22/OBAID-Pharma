using System.Text.Json;

namespace OBAID_Pharma.Web.Extensions
{
    // OBAID Pharma.Web/Extensions/SessionExtensions.cs
    public static class SessionExtensions
    {
        public static void SetObject<T>(this ISession session, string key, T value) =>
            session.SetString(key, JsonSerializer.Serialize(value));

        public static T GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}
