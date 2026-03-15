using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    public class Cache<TKey, TValue>

    {
        private class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime ExpirationTime { get; set; }
        }

        private Dictionary<TKey, CacheItem> cache = new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, int secondsToExpire)
        {
            cache[key] = new CacheItem
            {
                Value = value,
                ExpirationTime = DateTime.Now.AddSeconds(secondsToExpire)
            };
        }

        public TValue Get(TKey key)
        {
            if (!cache.ContainsKey(key))
                return default(TValue);

            var item = cache[key];

            if (DateTime.Now > item.ExpirationTime)
            {
                cache.Remove(key);
                return default(TValue);
            }

            return item.Value;
        }

        public void Remove(TKey key)
        {
            cache.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!cache.ContainsKey(key))
                return false;

            if (DateTime.Now > cache[key].ExpirationTime)
            {
                cache.Remove(key);
                return false;
            }

            return true;
        }
    }
}
