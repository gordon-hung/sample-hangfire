using Hangfire;
using SampleHangfire.AppOpenTelemetry.JobHandlers;
using SampleHangfire.ServiceDefaults;
using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

// Controllers, OpenAPI and the system clock shared by the sample apps
builder.AddServiceDefaults();

// Learn more about configuring Hangfire at https://docs.hangfire.io/en/latest/
builder.Services.AddHangfire(configuration => configuration
	.UseInMemoryStorage())
	.AddHangfireServer(options => options.SchedulePollingInterval = TimeSpan.FromSeconds(1));

builder.Services.AddSingleton<PerSecondJobHandler>();
builder.Services.AddSingleton<PerMinuteJobHandler>();
builder.Services.AddSingleton<PerHourJobHandler>();

//Learn more about configuring OpenTelemetry at https://learn.microsoft.com/zh-tw/dotnet/core/diagnostics/observability-with-otel
builder.Services.AddOpenTelemetry()
	.ConfigureResource(resource => resource
	.AddService("sample-hangfire-appopentelemetry-local"))
	.UseOtlpExporter(OtlpExportProtocol.Grpc, new Uri("http://127.0.0.1:4317"))
	.WithMetrics(metrics => metrics
		.AddMeter("SampleHangfire.")
		.AddAspNetCoreInstrumentation()
		.AddRuntimeInstrumentation()
		.AddProcessInstrumentation()
		.AddPrometheusExporter())
	.WithTracing(tracing => tracing
		.AddHangfireInstrumentation()
		.AddEntityFrameworkCoreInstrumentation()
		.AddHttpClientInstrumentation()
		.AddAspNetCoreInstrumentation(options => options.Filter = (httpContext) => !httpContext.Request.Path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase) &&
				!httpContext.Request.Path.StartsWithSegments("/live", StringComparison.OrdinalIgnoreCase) &&
				!httpContext.Request.Path.StartsWithSegments("/healthz", StringComparison.OrdinalIgnoreCase) &&
				!httpContext.Request.Path.StartsWithSegments("/metrics", StringComparison.OrdinalIgnoreCase) &&
				!httpContext.Request.Path.StartsWithSegments("/favicon.ico", StringComparison.OrdinalIgnoreCase) &&
				!httpContext.Request.Path.Value!.Equals("/api/events/raw", StringComparison.OrdinalIgnoreCase) &&
				!httpContext.Request.Path.Value!.EndsWith(".js", StringComparison.OrdinalIgnoreCase) &&
				!httpContext.Request.Path.StartsWithSegments("/_vs", StringComparison.OrdinalIgnoreCase)&&
				!httpContext.Request.Path.StartsWithSegments("/hangfire", StringComparison.OrdinalIgnoreCase)));

var app = builder.Build();

// Request pipeline with the Hangfire dashboard at /hangfire
app.UseServiceDefaults();

RecurringJobDefaults.AddOrUpdate((PerSecondJobHandler handler) => handler.ExecuteAsync(), "*/1 * * * * *");
RecurringJobDefaults.AddOrUpdate((PerMinuteJobHandler handler) => handler.ExecuteAsync(), "0 */1 * * * *");
RecurringJobDefaults.AddOrUpdate((PerHourJobHandler handler) => handler.ExecuteAsync(), "0 0 */1 * * *");

await app.RunAsync().ConfigureAwait(false);
