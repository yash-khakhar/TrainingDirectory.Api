using Microsoft.AspNetCore.Mvc;

namespace TrainingDirectory.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TraineeController : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTraineeById(int id)
        {

            // for testing, if api takes more than defined seconds then what response will be given to user.
            //await Task.Delay(TimeSpan.FromSeconds(20));

            if (Request.Headers.TryGetValue("X-Correlation-ID", out var correlationId))
            {
                Console.WriteLine($"[TARGET API] Received Request! Correlation ID: {correlationId}");
            }
            else
            {
                Console.WriteLine("[TARGET API] Warning: No Correlation ID found in headers!");
            }

            var dummyTraineeObj = new
            {
                Id = id,
                Name = $"Name - {id}",
                Role = "Trainee",
                Email = "trainee@dummy.com",
                TechStack = "MERN",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            return Ok(dummyTraineeObj);
        }
    }
}
