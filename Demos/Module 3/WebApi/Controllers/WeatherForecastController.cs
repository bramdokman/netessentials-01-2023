using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            // Security: Properly log authentication headers without exposing sensitive data
            if (Request.Headers.Authorization.Count > 0)
            {
                // Log only the authentication scheme, not the actual token/credentials
                foreach (var item in Request.Headers.Authorization)
                {
                    // Extract only the scheme (e.g., "Bearer", "Basic") without the actual token
                    var authParts = item?.Split(' ', 2);
                    if (authParts?.Length > 0)
                    {
                        _logger.LogInformation($"Authentication scheme used: {authParts[0]}");
                        // Security: Never log the actual token/credentials (authParts[1])
                    }
                }
            }

            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}