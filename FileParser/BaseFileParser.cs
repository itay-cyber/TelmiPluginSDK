using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelmiPluginSDK.FileParser
{
    public abstract class BaseFileParser<T> : IFileParser<T>
    {
        public abstract T ParseData(byte[] fileData);

        public virtual byte[] ReadRawData(string filePath)
        {
            byte[] fileBytes = [];
            try
            {
                fileBytes = File.ReadAllBytes(filePath);
            }
            catch (Exception e)
            {
                // ToDo: Error Handling;
                Console.WriteLine("error occured: " + e.Message);
            }
            return fileBytes;
        }
    }
}
