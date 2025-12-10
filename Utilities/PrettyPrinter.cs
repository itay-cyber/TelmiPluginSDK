using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TelmiPluginSDK.Utilities
{
    public static class PrettyPrinter
    {
        public static string SerializeJson(Dictionary<string, object> dict, bool prettify = true)
        {
            JsonSerializerOptions options = new() { WriteIndented = prettify };
            string serialized = string.Empty;
            try
            {
                serialized = JsonSerializer.Serialize(dict, options);
            }
            catch(NotSupportedException e)
            {
                Console.WriteLine("Data not supported: " + e.Message);
            }
            return serialized;
        }
    }
}
