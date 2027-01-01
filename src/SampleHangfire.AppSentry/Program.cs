using Hangfire;
using SampleHangfire.AppSentry.JobHandlers;
using SampleHangfire.ServiceDefaults;
using Serilog;
using Serilog.Exceptions;
using Sentry.Hangfire;

var builder = WebApplication.CreateBuilder(args);

// Controllers, OpenAPI and the system clock shared by the sample apps
builder.AddServiceDefaults();

// Learn more about configuring Hangfire at https://docs.hangfire.io/en/latest/
builder.Services.AddHangfire(configuration =>
{
	configuration.UseInMemoryStorage();
	// Learn more about configuring  Sentry at https://docs.sentry.io/platforms/dotnet/guides/aspnet/crons/hangfire/
	configuration.UseSentry();
})
	.AddHangfireServer(options => options.SchedulePollingInterval = TimeSpan.FromSeconds(15));

// Learn more about configuring  Serilog at https://github.com/serilog/serilog/wiki/Configuration-Basics
Log.Logger = new LoggerConfiguration()
	.ReadFrom.Configuration(builder.Configuration)
	.Enrich.WithExceptionDetails()
	.Enrich.WithProperty("ApplicationName", builder.Environment.ApplicationName)
	.Enrich.WithProperty("EnvironmentName", builder.Environment.EnvironmentName)
	.Enrich.WithProperty("RuntimeId", SequentialGuid.GuidV7.NewGuid())
	.Enrich.WithProperty("ApplicationStartAt", DateTimeOffset.UtcNow.ToString("u"))
	.Enrich.WithTraceIdentifier()
	.MinimumLevel.Debug()
	.CreateLogger();

builder.Logging.ClearProviders().AddSerilog();

builder.Host.UseSerilog();

// Learn more about configuring  Sentry at https://docs.sentry.io/platforms/dotnet/guides/aspnetcore/
builder.WebHost.UseSentry();

builder.Services.AddSingleton<PerMinuteJobHandler>();

var app = builder.Build();

// Request pipeline with the Hangfire dashboard at /hangfire
app.UseServiceDefaults();

RecurringJobDefaults.AddOrUpdate((PerMinuteJobHandler handler) => handler.ExecuteAsync(), "0 */1 * * * *");

await app.RunAsync().ConfigureAwait(false);
