using Microsoft.Data.Sqlite;

namespace CompanyKnowledgeChatbot.data;

internal static class VectorDatabase
{
	public const string CREATE_CHUNKS_TABLE = """
        CREATE VIRTUAL TABLE IF NOT EXISTS chunks USING fts5(
            title,
            content,
            tokenize = 'unicode61'
        );
        """;

	public const string DELETE_ALL_CHUNKS = """
        DELETE FROM chunks;
        """;

	public const string INSERT_CHUNK = """
        INSERT INTO chunks(title, content)
        VALUES ($title, $content);
        """;

	public const string SEARCH_CHUNKS = """
        SELECT title, content
        FROM chunks
        WHERE chunks MATCH $query
        ORDER BY bm25(chunks)
        LIMIT $limit;
        """;

	public static string GetConnectionString(IConfiguration config, SqliteOpenMode mode)
	{
		var dbPath = config.GetConnectionString("VectorDb");

		ArgumentException.ThrowIfNullOrWhiteSpace(dbPath);

		var fullPath = Path.GetFullPath(dbPath);

		if (mode != SqliteOpenMode.ReadOnly)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
		}

		return new SqliteConnectionStringBuilder
		{
			DataSource = fullPath,
			Mode = mode,
			Cache = SqliteCacheMode.Default,
			Pooling = true
		}.ToString();
	}
}