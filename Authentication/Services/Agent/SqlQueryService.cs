using Npgsql;

namespace Authentication.Services.Agent
{
    public class QueryResult
    {
        public List<string> Columns { get; set; } = [];
        public List<Dictionary<string, object?>> Rows { get; set; } = [];
        public int TotalRows { get; set; }
        public string? ErrorMessage { get; set; }
        public bool Success { get; set; }
    }

    public class SqlQueryService
    {
        private readonly string _connectionString;
        private const int MaxRows = 100;
        private const int TimeoutSeconds = 30;

        public SqlQueryService(IConfiguration configuration)
        {
            // Disable pooling to avoid "command already in progress" errors
            var baseString = configuration.GetConnectionString("ReadOnlyConnection")!;
            _connectionString = baseString + ";Pooling=false";
        }

        public async Task<QueryResult> ExecuteAsync(string sql)
        {
            var result = new QueryResult();

            try
            {
                await using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync();

                await using var cmd = new NpgsqlCommand(sql, conn)
                {
                    CommandTimeout = TimeoutSeconds
                };

                await using var reader = await cmd.ExecuteReaderAsync();

                // Get column names
                for (int i = 0; i < reader.FieldCount; i++)
                    result.Columns.Add(reader.GetName(i));

                // Read rows up to MaxRows
                int rowCount = 0;
                while (await reader.ReadAsync() && rowCount < MaxRows)
                {
                    var row = new Dictionary<string, object?>();
                    for (int i = 0; i < reader.FieldCount; i++)
                        row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);

                    result.Rows.Add(row);
                    rowCount++;
                }

                result.TotalRows = rowCount;
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }
    }
}