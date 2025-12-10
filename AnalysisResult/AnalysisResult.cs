namespace TelmiPluginSDK.AnalysisResult
{
	public class AnalysisResult(string anName, string summary) : IAnalysisResult
	{
        public bool IsSuccessful { get; } = true;
        public string AnalyzerName { get; set; } = anName;
        public string Summary { get; set; } = summary;

        public Dictionary<string, object>? AnalysisData { get; } = new Dictionary<string, object>();

        public void AddData(string key, object value)
        {
            AnalysisData?.Add(key, value);
        }
    }
}