using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelmiPluginSDK.AnalysisResult
{
    public class ErrorAnalysisResult(string anName, string summary): IAnalysisResult
    {
        public bool IsSuccessful => false;

        public string AnalyzerName { get; set; } = anName;
        public string Summary { get; set; } = summary;

        public Dictionary<string, object>? AnalysisData { get; } = null;

        public void AddData(string key, object value)
        {
            return;
        }
    }
}
