using System;
using System.Runtime.Caching;

namespace Cache
{
    public class GenericProxyCache<T> where T : class
    {
        private readonly ObjectCache _cache = MemoryCache.Default;

        public DateTimeOffset dt_default = ObjectCache.InfiniteAbsoluteExpiration;

        public T Get(string CacheItemName)
        {
            return Get(CacheItemName, dt_default);
        }

        public T Get(string CacheItemName, double dt_seconds)
        {
            return Get(CacheItemName, DateTimeOffset.Now.AddSeconds(dt_seconds));
        }

        public T Get(string CacheItemName, DateTimeOffset dt)
        {
            T existing = _cache.Get(CacheItemName) as T;

            if (existing == null)
            {
                try
                {
                    existing = (T)Activator.CreateInstance(typeof(T), new object[] { CacheItemName });

                    CacheItemPolicy policy = new CacheItemPolicy { AbsoluteExpiration = dt };
                    _cache.Set(CacheItemName, existing, policy);
                }
                catch (Exception)
                {
                    return null;
                }
            }

            return existing;
        }
    }
}