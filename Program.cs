using Pulsar.Client.MetricsDashboard.Components;
using Pulsar.Client.MetricsDashboard.Models;
using Pulsar.Client.MetricsDashboard.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<PulsarMetricsDashboardOptions>(
    builder.Configuration.GetSection("PulsarMetricsDashboard"));
builder.Services.AddHttpClient();
builder.Services.AddScoped<PulsarMetricsApiClient>();
builder.Services.AddScoped<PulsarMetricsSignalRClient>();
builder.Services.AddScoped<PulsarMetricsDashboardState>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
