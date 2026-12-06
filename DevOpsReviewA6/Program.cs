
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddHttpClient("SplunkHec")
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        var allowInvalidCert =
            builder.Configuration["SPLUNK_HEC_ALLOW_INVALID_CERT"];

        var handler = new HttpClientHandler();

        if (string.Equals(
            allowInvalidCert,
            "true",
            StringComparison.OrdinalIgnoreCase))
        {
            handler.ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
        }

        return handler;
    });

builder.Services.AddSingleton<SplunkHecQueue>();

builder.Services.AddHostedService(provider =>
    provider.GetRequiredService<SplunkHecQueue>());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// Log website requests to Splunk.
app.UseMiddleware<SplunkRequestLoggingMiddleware>();

app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
