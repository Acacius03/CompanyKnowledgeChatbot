using CompanyKnowledgeChatbot.Options;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace CompanyKnowledgeChatbot;

public sealed class LlmClient(HttpClient http, IOptions<ChatBotOptions> options)
{
	private readonly ChatBotOptions settings = options.Value;

	public async Task<string> CompleteAsync(
		string systemPrompt,
		string userPrompt,
		CancellationToken ct)
	{
		var endpoint = new Uri(settings.BaseUrl + settings.ChatCompletionsEndpoint);

		var payload = new
		{
			model = settings.Model,
			messages = new[]
			{
				new { role = "system", content = systemPrompt },
				new { role = "user", content = userPrompt }
			},
			temperature = settings.Temperature,
			max_tokens = settings.MaxAnswerTokens,
			stream = false
		};

		using var response = await http.PostAsJsonAsync(endpoint, payload, ct);

		var body = await response.Content.ReadAsStringAsync(ct);

		if (!response.IsSuccessStatusCode)
			throw new InvalidOperationException($"LLM server returned {(int)response.StatusCode}: {body}");

		using var document = JsonDocument.Parse(body);

		return document.RootElement
			.GetProperty("choices")[0]
			.GetProperty("message")
			.GetProperty("content")
			.GetString()
			?? "The model returned an empty response.";
	}
}
