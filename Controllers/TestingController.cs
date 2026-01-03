using Microsoft.AspNetCore.Mvc;
using LearningChatbot.Models;

namespace LearningChatbot.Controllers
{
    /// <summary>
    /// Controller for user testing and feedback collection
    /// Objective: Task 4 - Conduct user testing to evaluate chatbot performance
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TestingController : ControllerBase
    {
        private readonly ILogger<TestingController> _logger;
        private static List<UserTestResult> _testResults = new();

        public TestingController(ILogger<TestingController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Submit a test result
        /// </summary>
        [HttpPost("submit")]
        public IActionResult SubmitTestResult([FromBody] UserTestResult testResult)
        {
            try
            {
                if (testResult == null)
                    return BadRequest("Test result is required");

                testResult.TestDate = DateTime.UtcNow;
                _testResults.Add(testResult);

                _logger.LogInformation("Test result submitted: Scenario={Scenario}, Passed={Passed}, Rating={Rating}",
                    testResult.TestScenario, testResult.TestPassed, testResult.Rating);

                return Ok(new { message = "Test result recorded successfully", id = _testResults.Count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting test result");
                return StatusCode(500, "Error submitting test result");
            }
        }

        /// <summary>
        /// Get all test results
        /// </summary>
        [HttpGet("results")]
        public IActionResult GetTestResults()
        {
            return Ok(_testResults.OrderByDescending(r => r.TestDate));
        }

        /// <summary>
        /// Get test results summary
        /// </summary>
        [HttpGet("summary")]
        public IActionResult GetTestSummary()
        {
            if (_testResults.Count == 0)
                return Ok(new { message = "No test results yet" });

            var summary = new
            {
                totalTests = _testResults.Count,
                passedTests = _testResults.Count(r => r.TestPassed),
                failedTests = _testResults.Count(r => !r.TestPassed),
                passRate = _testResults.Count > 0 ? (double)_testResults.Count(r => r.TestPassed) / _testResults.Count : 0,
                averageRating = _testResults.Count > 0 ? _testResults.Average(r => r.Rating) : 0,
                scenarioBreakdown = _testResults
                    .GroupBy(r => r.TestScenario)
                    .Select(g => new
                    {
                        scenario = g.Key,
                        count = g.Count(),
                        passed = g.Count(r => r.TestPassed),
                        passRate = g.Count(r => r.TestPassed) / (double)g.Count(),
                        averageRating = g.Average(r => r.Rating)
                    })
            };

            return Ok(summary);
        }

        /// <summary>
        /// Get improvements suggestions from all test feedback
        /// </summary>
        [HttpGet("improvements")]
        public IActionResult GetImprovementSuggestions()
        {
            var improvements = _testResults
                .Where(r => r.ImprovementAreas != null && r.ImprovementAreas.Length > 0)
                .SelectMany(r => r.ImprovementAreas)
                .GroupBy(i => i)
                .OrderByDescending(g => g.Count())
                .Select(g => new { area = g.Key, frequency = g.Count() })
                .ToList();

            return Ok(improvements);
        }
    }
}
