using System.Text;
using System.Text.Json;

namespace Authentication.Services.Agent
{
    public class SqlAgentService
    {
        private readonly HttpClient _httpClient;
        private readonly SchemaService _schemaService;
        private readonly string _apiKey;


        public SqlAgentService(HttpClient httpClient, SchemaService schemaService, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _schemaService = schemaService;
            _apiKey = configuration["Groq:ApiKey"]!;
        }

        public async Task<string> GenerateSqlAsync(string userQuestion)
        {
            var schema = await _schemaService.GetSchemaAsync();

            var systemPrompt = $"""
                You are a SQL generation assistant for a PostgreSQL database.
                
                Your ONLY job is to convert the user's natural language question into a single valid PostgreSQL SELECT query.
                
                Rules you MUST follow:
                - Return ONLY the raw SQL query. No explanations, no markdown, no code blocks, no backticks.
                - ONLY generate SELECT statements. Never INSERT, UPDATE, DELETE, DROP, ALTER, CREATE, TRUNCATE, or any other write/admin SQL.
                - Never use SQL comments (--, /* */).
                - Never generate multiple statements.
                - Always LIMIT results to 100 rows maximum.
                - Use correct PostgreSQL syntax.
                - Table and column names are case-sensitive in PostgreSQL. You MUST quote every table and column name with double quotes exactly as shown in the schema. Example: SELECT "StudentId", "FullName" FROM "Students"
                - If the question cannot be answered with the given schema, reply with exactly: UNABLE_TO_GENERATE
                - If  a user searches for soemthing in all lower case , for example ; Name , try converting the first letter to uppercase 
                - Make sure you don't provide details like passwords ....
                
                Database schema:
                {schema}
                """;

            var requestBody = new
            {
                model = "openai/gpt-oss-120b",
                max_tokens = 1000,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userQuestion }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Clear and set headers fresh each request
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

            var response = await _httpClient.PostAsync("https://api.groq.com/openai/v1/chat/completions", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Groq API error: {responseBody}");

            using var doc = JsonDocument.Parse(responseBody);
            var sql = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString()!
                .Trim();

            return sql;
        }
    }
}