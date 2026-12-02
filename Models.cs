namespace CompanyKnowledgeChatbot;

public sealed record ChatRequest(string Message);
public sealed record SourceItem(string Title, string Excerpt);
public sealed record ChatResponse(string Answer, IReadOnlyList<SourceItem> Sources);
public sealed record RetrievedChunk(string Title, string Content);
