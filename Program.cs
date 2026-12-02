using CompanyKnowledgeChatbot;
using CompanyKnowledgeChatbot.data;
using CompanyKnowledgeChatbot.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ChatBotOptions>(
	builder.Configuration.GetSection(ChatBotOptions.SettingsKey));

builder.Services.AddSingleton<VectorDatabaseReader>();

builder.Services.AddHttpClient<LlmClient>(
	client => client.Timeout = TimeSpan.FromMinutes(3));

builder.Services.AddScoped<RagChatService>();

// Handle console commands before starting the web server.
if (args.Contains("--ingest", StringComparer.OrdinalIgnoreCase))
{
	var options = builder.Configuration
		.GetSection(ChatBotOptions.SettingsKey)
		.Get<ChatBotOptions>()
		?? throw new InvalidOperationException("ChatBotOptions not configured.");

	var writer = new VectorDatabaseWriter(builder.Configuration);

	await writer.InitializeAsync();

	var count = await writer.IngestDirectoryAsync(
		options.RagDocumensPath);

	Console.WriteLine();
	Console.WriteLine($"Successfully indexed {count} chunks.");
	Console.WriteLine("Ingestion completed.");

	return;
}

// Normal web server startup
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () =>
	Results.Ok(new { status = "ok" }));

app.MapPost("/api/chat", async (
	ChatRequest request,
	RagChatService chat,
	CancellationToken ct) =>
{
	if (string.IsNullOrWhiteSpace(request.Message))
		return Results.BadRequest(new
		{
			error = "Please enter a question."
		});

	if (request.Message.Length > 4000)
		return Results.BadRequest(new
		{
			error = "Question is too long (maximum 4,000 characters)."
		});

	var response = await chat.AskAsync(request.Message, ct);

	return Results.Ok(response);
});

app.MapFallbackToFile("index.html");

app.Run();