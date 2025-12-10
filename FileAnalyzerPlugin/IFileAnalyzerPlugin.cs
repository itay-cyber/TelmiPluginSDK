using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TelmiPluginSDK.AnalysisResult;
using TelmiPluginSDK.FileParser;

namespace TelmiPluginSDK.FileAnalyzerPlugin
{
	public interface IFileAnalyzerPlugin<T>
	{
		IFileParser<T> FileParser { get; }
		string PluginName { get; }
		IAnalysisResult Analyze(string filePath);
		
	}
}
