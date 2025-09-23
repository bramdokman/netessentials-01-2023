using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Polly;
using Polly.Extensions.Http;
using System.Net;
using System.Net.Http.Headers;

namespace HttpClientApp;

// Used Nuget packages:
// Microsoft.Extensions.DependencyInjection
// Microsoft.Extensions.Http
// Microsoft.Extensions.Http.Polly
// Newtonsoft.Json
public class Program
{
    static void Main(string[] args)
    {
        BasicClient();
        //DIClient();
        //StrongClient();
        //PostClient();
        //AuthClient();
    }

    private static void BasicClient()
    {
        HttpClient client = new HttpClient();
        client.BaseAddress = new Uri("https://localhost:8001/");

        var response = client.GetAsync("WeatherForecast").Result;
        if (response.IsSuccessStatusCode)
        {
            var strData = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(strData);
        }
    }
    private static void DIClient()
    {
        var factory = new DefaultServiceProviderFactory();
        var services = new ServiceCollection();
        var builder = factory.CreateBuilder(services);
        builder.AddHttpClient("weather", opts =>
        {
            opts.BaseAddress = new Uri("https://localhost:8001/");
        })
            .SetHandlerLifetime(TimeSpan.FromMinutes(5)) // Default is 2 minutes
            .AddPolicyHandler(msg =>
            { 
                // Retry mechanisms
                // From Microsoft.Extensions.Http.Polly
                return HttpPolicyExtensions
                    .HandleTransientHttpError()
                    .OrResult(m => m.StatusCode == HttpStatusCode.NotFound)
                    .WaitAndRetryAsync(3, retAttempt => TimeSpan.FromSeconds(5));
            });

        var provider = builder.BuildServiceProvider();

        var clientFactory = provider.GetRequiredService<IHttpClientFactory>();
        var client = clientFactory.CreateClient("weather");
        var response = client.GetAsync("WeatherForecast").Result;
        if (response.IsSuccessStatusCode)
        {
            var strData = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(strData);
        }
    }
    private static void StrongClient()
    {
        var factory = new DefaultServiceProviderFactory();
        var services = new ServiceCollection();
        var builder = factory.CreateBuilder(services);
        builder.AddHttpClient<WeatherForecastProxy>(opts =>
        {
            opts.BaseAddress = new Uri("https://localhost:8001/");
        });
        var provider = builder.BuildServiceProvider();
        var service = provider.GetService<WeatherForecastProxy>();
        var result = service?.GetWeather();
        if (result != null)
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Date}, {item.TemperatureC}, {item.Summary}");
            }
    }
    private static void PostClient()
    {
        var factory = new DefaultServiceProviderFactory();
        var services = new ServiceCollection();
        var builder = factory.CreateBuilder(services);
        builder.AddHttpClient("weather", opts =>
        {
            opts.BaseAddress = new Uri("https://localhost:8001/");
        });
        var provider = builder.BuildServiceProvider();

        var clientFactory = provider.GetRequiredService<IHttpClientFactory>();
        var client = clientFactory.CreateClient("weather");

        var item = new WeatherForecast { Date = DateTime.Now, Summary = "Mottig", TemperatureC = 31 };
        var content = new StringContent(JsonConvert.SerializeObject(item));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        var response = client.PostAsync("WeatherForecast", content).Result;
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine(response.Headers.Location);
        }
    }
    private static void AuthClient()
    {
        // Security: Load sensitive credentials from configuration, not hardcoded
        // For production, use environment variables, Azure Key Vault, or other secure storage
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var factory = new DefaultServiceProviderFactory();
        var services = new ServiceCollection();
        var builder = factory.CreateBuilder(services);

        // Get credentials from configuration
        var bearerToken = configuration["Authentication:BearerToken"] ?? Environment.GetEnvironmentVariable("AUTH_BEARER_TOKEN");
        var username = configuration["Authentication:Username"] ?? Environment.GetEnvironmentVariable("AUTH_USERNAME");
        var password = configuration["Authentication:Password"] ?? Environment.GetEnvironmentVariable("AUTH_PASSWORD");
        var domain = configuration["Authentication:Domain"] ?? Environment.GetEnvironmentVariable("AUTH_DOMAIN");

        builder.AddHttpClient("weather", opts =>
        {
            opts.BaseAddress = new Uri("https://localhost:8001/");
            if (!string.IsNullOrEmpty(bearerToken))
            {
                opts.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", bearerToken);
            }
        })
        .ConfigurePrimaryHttpMessageHandler(() =>
        {
            var handler = new HttpClientHandler
            {
                UseCookies = true
            };

            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                handler.Credentials = new NetworkCredential(username, password, domain);
            }

            return handler;
        });

        var provider = builder.BuildServiceProvider();

        var clientFactory = provider.GetRequiredService<IHttpClientFactory>();
        var client = clientFactory.CreateClient("weather");
        var response = client.GetAsync("WeatherForecast").Result;
        if (response.IsSuccessStatusCode)
        {
            var strData = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(strData);
        }
    }
}