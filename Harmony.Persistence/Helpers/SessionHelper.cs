using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Harmony.Persistence.Helpers
{
    public static class SessionHelper
    {
        public static void Set<T>(this ISession sesion, string key, T value)
        {
            sesion.SetString(key, JsonConvert.SerializeObject(value));
        }

        public static T? Get<T>(this ISession sesion, string key)
        {
            var value = sesion.GetString(key);
            return value == null ? default : JsonConvert.DeserializeObject<T>(value);
        }
    }
}
