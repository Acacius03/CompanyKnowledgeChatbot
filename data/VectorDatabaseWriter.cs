using Microsoft.Data.Sqlite;
using System.Text;
using System.Text.RegularExpressions;

namespace CompanyKnowledgeChatbot.data;

public sealed partial class VectorDatabaseWriter(IConfiguration config)
{
	private readonly string _connectionString = VectorDatabase.GetConnectionString(config, SqliteOpenMode.ReadWriteCreate);

	public async Task InitializeAsync()
	{
		await using var connection = new SqliteConnection(_connectionString);
		await connection.OpenAsync();

		await using var command = connection.CreateCommand();

		command.CommandText = VectorDatabase.CREATE_CHUNKS_TABLE;

		await command.ExecuteNonQueryAsync();
	}

	public async Task<int> IngestDirectoryAsync(string directory)
	{
		var fullDirectory = Path.GetFullPath(directory);

		if (!Directory.Exists(fullDirectory))
			throw new DirectoryNotFoundException(fullDirectory);

		await using var connection = new SqliteConnection(_connectionString);
		await connection.OpenAsync();

		await using var transaction = await connection.BeginTransactionAsync();

		await using (var clear = connection.CreateCommand())
		{
			clear.Transaction = (SqliteTransaction?)transaction;
			clear.CommandText = VectorDatabase.DELETE_ALL_CHUNKS;

			await clear.ExecuteNonQueryAsync();
		}

		await using var insert = connection.CreateCommand();

		insert.Transaction = (SqliteTransaction?)transaction;
		insert.CommandText = VectorDatabase.INSERT_CHUNK;

		var titleParameter = insert.Parameters.Add("$title", SqliteType.Text);

		var contentParameter = insert.Parameters.Add("$content", SqliteType.Text);

		await insert.PrepareAsync();

		var inserted = 0;

		var files = Directory.EnumerateFiles(
			fullDirectory,
			"*.*",
			SearchOption.AllDirectories);

		foreach (var file in files.Where(f =>
			f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) ||
			f.EndsWith(".md", StringComparison.OrdinalIgnoreCase)))
		{
			var text = await File.ReadAllTextAsync(file, Encoding.UTF8);

			var title = Path.GetRelativePath(fullDirectory, file);

			foreach (var chunk in SplitIntoChunks(text, 1800, 250))
			{
				if (string.IsNullOrWhiteSpace(chunk))
					continue;

				titleParameter.Value = title;
				contentParameter.Value = chunk;

				await insert.ExecuteNonQueryAsync();

				inserted++;
			}
		}

		await transaction.CommitAsync();

		return inserted;
	}

	private static IEnumerable<string> SplitIntoChunks(
		string text,
		int maxChars,
		int overlap)
	{
		text = HorizontalSpaceRegex()
			.Replace(text.Replace("\r\n", "\n"), " ")
			.Trim();

		if (text.Length == 0)
			yield break;

		var start = 0;

		while (start < text.Length)
		{
			var end = Math.Min(start + maxChars, text.Length);

			if (end < text.Length)
			{
				var boundary = text.LastIndexOfAny(
					['.', '\n', '!', '?'],
					end - 1,
					end - start);

				if (boundary > start + maxChars / 2)
					end = boundary + 1;
			}

			yield return text[start..end].Trim();

			if (end >= text.Length)
				break;

			start = Math.Max(start + 1, end - overlap);
		}
	}

	[GeneratedRegex(@"[ \t]+")]
	private static partial Regex HorizontalSpaceRegex();
}
