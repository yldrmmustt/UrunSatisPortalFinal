using Microsoft.AspNetCore.Http;
using System.Text.Json; // JSON çevirici

namespace UrunSatisPortal.Extensions
{
    public static class SessionExtensions
    {
        // Nesneyi JSON'a çevirip kaydeder
        public static void SetObject(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // JSON'dan nesneye geri çevirir
        public static T? GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}