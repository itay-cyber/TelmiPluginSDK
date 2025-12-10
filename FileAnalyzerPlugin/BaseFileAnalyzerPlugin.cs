using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TelmiPluginSDK.AnalysisResult;
using TelmiPluginSDK.FileParser;

namespace TelmiPluginSDK.FileAnalyzerPlugin
{
    public abstract class BaseFileAnalyzerPlugin<T> : IFileAnalyzerPlugin<T>
    {
        public virtual string PluginName => throw new NotImplementedException();
        public virtual string PluginDescription => throw new NotImplementedException();

        public abstract IFileParser<T> FileParser { get; }

        public abstract IAnalysisResult Analyze(string filePath);
    }
}
