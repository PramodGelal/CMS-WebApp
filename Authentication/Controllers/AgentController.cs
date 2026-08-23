using Authentication.Services.Agent;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    public class AgentController : Controller
    {
        private readonly SqlAgentService _sqlAgentService;
        private readonly SqlValidatorService _sqlValidatorService;
        private readonly SqlQueryService _sqlQueryService;

        //Constructor DI
        public AgentController( SqlAgentService a, SqlValidatorService b, SqlQueryService c)
        {
            _sqlAgentService = a;
            _sqlValidatorService = b;
            _sqlQueryService = c;
        }

        //View Page
        public IActionResult Index()
        {
            return View("/Views/Agent/AgentView.cshtml");
        }

        // API Endpoint that is called by JS(from view page)
        [HttpPost]
        [Route("api/agent/ask")]
        public async Task<IActionResult> Ask([FromBody] AskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Question))
                return BadRequest(new { error = "Question cannot be empty." });

            // Step 1: Generate SQL from natural language
            string sql;
            try
            {
                sql = await _sqlAgentService.GenerateSqlAsync(request.Question);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"AI error: {ex.Message}" });
            }

            // Step 2: Validate the SQL
            var validation = _sqlValidatorService.Validate(sql);
            if (!validation.IsValid)
                return BadRequest(new { error = validation.ErrorMessage, generatedSql = sql });

            // Step 3: Execute the SQL
            var result = await _sqlQueryService.ExecuteAsync(sql);
            if (!result.Success)
                return StatusCode(500, new { error = result.ErrorMessage, generatedSql = sql });

            return Ok(new
            {
                question = request.Question,
                generatedSql = sql,
                columns = result.Columns,
                rows = result.Rows,
                totalRows = result.TotalRows
            });
        }
    }

    public class AskRequest
    {
        public string? Question { get; set; }
    }
}