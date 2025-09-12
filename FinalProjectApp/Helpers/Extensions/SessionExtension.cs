using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectApp.Helpers.Extensions
{
    public static class SessionExtensions
    {
        /// <summary>
        /// Session-a istənilən tip obyekt əlavə etmək
        /// </summary>
        public static void Set<T>(this ISession session, string key, T value)
        {
            if (value == null)
            {
                session.Remove(key);
                return;
            }

            var json = JsonSerializer.Serialize(value);
            session.SetString(key, json);
        }

        /// <summary>
        /// Session-dan istənilən tip obyekt oxumaq
        /// </summary>
        public static T? Get<T>(this ISession session, string key)
        {
            var json = session.GetString(key);
            return json == null ? default : JsonSerializer.Deserialize<T>(json);
        }
    }
}
