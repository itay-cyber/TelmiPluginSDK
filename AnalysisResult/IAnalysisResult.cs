using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelmiPluginSDK.AnalysisResult
{
    public interface IAnalysisResult
    {
        bool IsSuccessful { get; }
        string AnalyzerName { get; set; }

        string Summary { get; set; }

        Dictionary<string, object>? AnalysisData { get; }

        void AddData(string key, object value);

    }
}
