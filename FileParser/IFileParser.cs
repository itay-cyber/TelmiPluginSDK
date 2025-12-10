using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelmiPluginSDK.FileParser
{
    public interface IFileParser<T>
    {
        /// <summary>
        /// interface for parsing different file formats implemented internally by plugins
        /// </summary> 
        byte[] ReadRawData(string filePath);
        T ParseData(byte[] fileData);

    }
}
