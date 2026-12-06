
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;

public class SplunkRequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly SplunkHecQueue _queue;

    public SplunkRequestLoggingMiddleware(
        RequestDelegate next,
        SplunkHecQueue queue)
    {
        _next = next;
        _queue = queue;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            _queue.Enqueue(new
            {
                method = context.Request.Method,
                path = context.Request.Path.Value,
                statusCode = context.Response.StatusCode,
                durationMs = stopwatch.ElapsedMilliseconds,
                application = "DevOpsReviewA6"
            });
        }
    }
}

public class SplunkHecQueue : BackgroundService
{
    private readonly Channel<object> _events =
        Channel.CreateBounded<object>(1000);

    private readonly IHttpClientFactory _httpFactory;
    private readonly ILogger<SplunkHecQueue> _logger;
    private readonly string? _url;
    private readonly string? _token;

    public SplunkHecQueue(
        IHttpClientFactory httpFactory,
        IConfiguration configuration,
        ILogger<SplunkHecQueue> logger)
    {
        _httpFactory = httpFactory;
        _logger = logger;

        _url = configuration["SPLUNK_HEC_URL"];
        _token = configuration["SPLUNK_HEC_TOKEN"];
    }

    public void Enqueue(object data)
    {
        if (!string.IsNullOrWhiteSpace(_url) &&
            !string.IsNullOrWhiteSpace(_token))
        {
            _events.Writer.TryWrite(data);
        }
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var client = _httpFactory.CreateClient("SplunkHec");
        client.Timeout = TimeSpan.FromSeconds(10);

        await foreach (var item in
            _events.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                var payload = JsonSerializer.Serialize(new
                {
                    time = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    sourcetype = "aspnet:request",
                    @event = item
                });

                using var request = new HttpRequestMessage(
                    HttpMethod.Post, _url);

                request.Headers.Authorization =
                    new AuthenticationHeaderValue(
                        "Splunk", _token);

                request.Content = new StringContent(
                    payload,
                    Encoding.UTF8,
                    "application/json");

                using var response = await client.SendAsync(
                    request, stoppingToken);

                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
                when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex, "Failed to send event to Splunk");
            }
        }
    }
}
