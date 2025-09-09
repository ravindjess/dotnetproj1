using Microsoft.AspNetCore.Mvc;

namespace HelloWorldApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloWorldController : ControllerBase
    {
        private readonly ILogger<HelloWorldController> _logger;

        public HelloWorldController(ILogger<HelloWorldController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get()
        {
            _logger.LogInformation("Hello World endpoint called");
            return Ok(new { 
                message = "Hello, ============== Jesus =================== World!", 
                timestamp = DateTime.UtcNow,
                status = "Success"
            });
        }

        [HttpGet("{name}")]
        public IActionResult GetWithName(string name)
        {
            _logger.LogInformation("Hello World endpoint called with name: {Name}", name);
            return Ok(new { 
                message = $"Hello, {name}!", 
                timestamp = DateTime.UtcNow,
                status = "Success"
            });
        }

        [HttpPost]
        public IActionResult Post([FromBody] HelloRequest request)
        {
            _logger.LogInformation("Hello World POST called for {Name}", request.Name);
            return Ok(new { 
                message = $"Hello, {request.Name}! Your message: {request.Message}", 
                timestamp = DateTime.UtcNow,
                status = "Success",
                receivedData = request
            });
        }

        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { 
                status = "Healthy", 
                timestamp = DateTime.UtcNow,
                service = "HelloWorld API",
                version = "1.0.0"
            });
        }
    }

    public class HelloRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}