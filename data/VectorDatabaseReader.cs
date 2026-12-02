using Microsoft.Data.Sqlite;
using System.Text.RegularExpressions;

namespace CompanyKnowledgeChatbot.data;

public sealed partial class VectorDatabaseReader(IConfiguration config)
{
	private readonly string _connectionString = VectorDatabase.GetConnectionString(config, SqliteOpenMode.ReadOnly);

	public string[] ExtractWordTokens(string input) => [.. WordTokenRegex()
			.Matches(input.ToLowerInvariant())
			.Select(m => m.Value)
			.Distinct()
			.Take(12)
			.Select(term => "\"" + term.Replace("\"", "\"\"") + "\"")];

	public async Task<List<RetrievedChunk>> SearchAsync(string question, int limit = 5)
	{
		var terms = ExtractWordTokens(question);

		if (terms.Length == 0) return [];

		var matchExpression = string.Join(" OR ", terms);

		await using var connection = new SqliteConnection(_connectionString);
		await connection.OpenAsync();

		await using var command = connection.CreateCommand();

		command.CommandText = VectorDatabase.SEARCH_CHUNKS;

		command.Parameters.AddWithValue("$query", matchExpression);
		command.Parameters.AddWithValue("$limit", Math.Clamp(limit, 1, 20));

		var results = new List<RetrievedChunk>();

		await using var reader = await command.ExecuteReaderAsync();

		while (await reader.ReadAsync())
		{
			results.Add(new RetrievedChunk(reader.GetString(0), reader.GetString(1)));
		}

		return results;
	}

	[GeneratedRegex(@"[\p{L}\p{N}_]{2,}")]
	private static partial Regex WordTokenRegex();
}

