using System.ComponentModel;
using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using ModelContextProtocol.Server;

namespace MCP.SqlServer;

[McpServerToolType]
public sealed class SqlServerTools(IConfiguration configuration)
{
    [McpServerTool, Description("Executes a read-only SQL query against the configured SQL Server connection.")]
    public async Task<string> ExecuteReadOnlyQueryAsync(
        [Description("A SELECT query to execute.")] string query,
        [Description("Maximum number of rows to return. Defaults to 100 and is capped at 500.")] int maxRows = 100,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return "The query cannot be empty.";
        }

        var normalizedQuery = query.TrimStart();
        if (!normalizedQuery.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase)
            && !normalizedQuery.StartsWith("WITH", StringComparison.OrdinalIgnoreCase))
        {
            return "Only read-only SELECT/WITH queries are allowed.";
        }

        maxRows = Math.Clamp(maxRows, 1, 500);

        var connectionString = configuration.GetConnectionString("SqlServer");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return "Connection string 'ConnectionStrings:SqlServer' is not configured.";
        }

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(query, connection)
        {
            CommandType = CommandType.Text,
            CommandTimeout = 30
        };

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var rows = new List<Dictionary<string, object?>>();

        while (rows.Count < maxRows && await reader.ReadAsync(cancellationToken))
        {
            var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }

            rows.Add(row);
        }

        return JsonSerializer.Serialize(rows);
    }
}
