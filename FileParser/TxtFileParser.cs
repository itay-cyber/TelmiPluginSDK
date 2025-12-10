using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelmiPluginSDK.FileParser
{
    public class TxtFileParser : BaseFileParser<string>
    {
        public override string ParseData(byte[] fileData)
        {
            string result = string.Empty;
            try
            {
                result = Encoding.UTF8.GetString(fileData);
            }
            catch (Exception e)
            {
                // Todo Error Handling
                Console.WriteLine("Error in parsing data: " + e.Message);
            }
            return result;
        }
        
    }
}
