using System;
using System.Web;
using System.Web.Caching;

namespace RMS.Web.Helpers
{
    public interface IMemoryCache
    {
        T Get<T>(string key);
        bool TryGetValue<T>(string key, out T value);
        void Set<T>(string key, T value, TimeSpan absoluteExpirationRelativeToNow);
    }

    public class AppMemoryCache : IMemoryCache
    {
        public T Get<T>(string key)
        {
            var val = HttpRuntime.Cache.Get(key);
            if (val is T typed) return typed;
            return default(T);
        }

        public bool TryGetValue<T>(string key, out T value)
        {
            var val = HttpRuntime.Cache.Get(key);
            if (val is T typed)
            {
                value = typed;
                return true;
            }
            value = default(T);
            return false;
        }

        public void Set<T>(string key, T value, TimeSpan absoluteExpirationRelativeToNow)
        {
            HttpRuntime.Cache.Insert(
                key,
                value,
                null,
                DateTime.UtcNow.Add(absoluteExpirationRelativeToNow),
                Cache.NoSlidingExpiration);
        }
    }
}
