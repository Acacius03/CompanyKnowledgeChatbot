namespace CompanyKnowledgeChatbot.Options;

public class ChatBotOptions
{
	public const string SettingsKey = "ChatBot";

	public string ChatCompletionsEndpoint { get; set; } = string.Empty;

	public int MaxContextChunks { get; set; } = 5;
	public int MaxAnswerTokens { get; set; } = 300;
	public double Temperature { get; set; } = 0.1d;

	public string RagDocumensPath { get; set; } = "RagDocuments";

	public string BaseUrl => $"http://{ModelHost}:{ModelPort}/";

	public string Model { get; set; } = string.Empty;
	public string ModelHost { get; set; } = "127.0.0.1";
	public int ModelPort { get; set; } = 8081;
	public uint MaxContextSize { get; set; } = 4096;
}