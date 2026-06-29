using Npgsql;

namespace Authentication.Services.Agent
{
    public class SchemaService
    {
        private readonly string _connectionString;

        public SchemaService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ReadOnlyConnection")!;
        }

        public async Task<string> GetSchemaAsync()
        {
            var schema = new System.Text.StringBuilder();

            // Get all table names
            var tables = new List<string>();

            await using (var conn = new NpgsqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                await using var cmd = new NpgsqlCommand(@"
                    SELECT table_name 
                    FROM information_schema.tables 
                    WHERE table_schema = 'public' 
                    AND table_type = 'BASE TABLE'
                    ORDER BY table_name", conn);

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                    tables.Add(reader.GetString(0));
            }

            // Get columns for each table using a fresh connection each time
            foreach (var table in tables)
            {
                schema.AppendLine($"Table: {table}");

                await using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync();

                await using var cmd = new NpgsqlCommand(@"
                    SELECT column_name, data_type 
                    FROM information_schema.columns 
                    WHERE table_schema = 'public' 
                    AND table_name = @table
                    ORDER BY ordinal_position", conn);

                cmd.Parameters.AddWithValue("table", table);

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                    schema.AppendLine($"  - {reader.GetString(0)} ({reader.GetString(1)})");

                schema.AppendLine();
            }

            return schema.ToString();
        }
    }
}