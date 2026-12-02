# Company Knowledge Chatbot (.NET 8)

A small ASP.NET Core application that serves its own web UI and calls a local
OpenAI-compatible inference server such as llama.cpp.

## Requirements

- .NET 8 SDK
- llama.cpp server or another OpenAI-compatible local chat-completions endpoint
- A GGUF instruction model suitable for your hardware

## 1. Start the local LLM

Example with llama.cpp:

```bash
llama-server \
  -m ./Qwen2.5-0.5B-Instruct-Q4_K_M.gguf \
  -c 2048 \
  -np 1 \
  --host 127.0.0.1 \
  --port 8080
```

The app expects `http://localhost:8080/v1/chat/completions` by default.

## 2. Add knowledge documents

Put `.txt` and `.md` files under `KnowledgeBase/`. They are indexed at startup.
This starter uses character-based chunking and SQLite FTS5 keyword retrieval.

## 3. Run

```bash
dotnet restore
dotnet run
```

Open the URL printed by ASP.NET Core.

## 4. Rebuild the index

```bash
curl -X POST http://localhost:5000/api/admin/reindex
```

Use the actual local URL and port printed by `dotnet run`.

## Configuration

Edit `appsettings.json`:

- `LlmBaseUrl`: base URL of local inference server
- `ChatCompletionsPath`: chat completions route
- `Model`: model label sent to the inference server
- `MaxContextChunks`: number of retrieved chunks
- `MaxAnswerTokens`: maximum generated answer length
- `DatabasePath`: SQLite database file
- `KnowledgeBasePath`: source document directory

## API

- `GET /api/health`
- `POST /api/chat` with `{ "message": "..." }`
- `POST /api/admin/reindex`

## Before production

This is a runnable starter, not a hardened enterprise deployment:

1. Retrieval is SQLite FTS5 keyword search, not semantic vector search. Add embeddings
   and a vector index for semantic retrieval.
2. Protect `/api/admin/reindex` with admin authentication before deployment.
3. Add employee authentication and enforce document-level authorization during retrieval.
4. Add bounded queues, rate limits, timeouts and load testing for 100+ concurrent users.
   Many connected HTTP users do not mean the small local model can generate 100 answers
   simultaneously.
5. Add PDF/DOCX extraction, document versioning and background ingestion as required.
6. This starter waits for generation to finish before returning. Add SSE for token streaming.
