using System.Text.RegularExpressions;

namespace Authentication.Services.Agent
{
    public class SqlValidationResult
    {
        public bool IsValid { get; set; }
        public string? ErrorMessage { get; set; }

        public static SqlValidationResult Valid() => new() { IsValid = true };
        public static SqlValidationResult Invalid(string reason) => new() { IsValid = false, ErrorMessage = reason };
    }

    public class SqlValidatorService
    {
        private static readonly string[] BlockedKeywords =
        [
            "INSERT", "UPDATE", "DELETE", "DROP", "ALTER", "CREATE",
            "TRUNCATE", "EXECUTE", "EXEC", "COPY", "GRANT", "REVOKE",
            "MERGE", "REPLACE", "CALL", "DO", "SET", "SHOW"
        ];

        public SqlValidationResult Validate(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                return SqlValidationResult.Invalid("No SQL query was generated.");

            if (sql.Trim().Equals("UNABLE_TO_GENERATE", StringComparison.OrdinalIgnoreCase))
                return SqlValidationResult.Invalid("The AI could not generate a query for that question.");

            var normalized = sql.Trim().ToUpperInvariant();

            // Must start with SELECT
            if (!normalized.StartsWith("SELECT"))
                return SqlValidationResult.Invalid("Only SELECT queries are allowed.");

            // Reject SQL comments
            if (normalized.Contains("--") || normalized.Contains("/*") || normalized.Contains("*/"))
                return SqlValidationResult.Invalid("SQL comments are not allowed.");

            // Reject multiple statements
            var withoutLastSemicolon = normalized.TrimEnd().TrimEnd(';');
            if (withoutLastSemicolon.Contains(';'))
                return SqlValidationResult.Invalid("Multiple SQL statements are not allowed.");

            // Reject blocked keywords
            foreach (var keyword in BlockedKeywords)
            {
                var pattern = $@"\b{keyword}\b";
                if (Regex.IsMatch(normalized, pattern))
                    return SqlValidationResult.Invalid($"Keyword '{keyword}' is not allowed.");
            }

            return SqlValidationResult.Valid();
        }
    }
}