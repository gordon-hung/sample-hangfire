using SampleHangfire.AppRecurringJobs.JobHandlers;
using SampleHangfire.ServiceDefaults;
using Hangfire;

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

var app = builder.Build();

// Request pipeline with the Hangfire dashboard at /hangfire
app.UseServiceDefaults();

RecurringJob.AddOrUpdate(
	nameof(PerSecondJobHandler),
	(PerSecondJobHandler handler) => handler.ExecuteAsync(),
	"*/1 * * * * *",
	new RecurringJobOptions
	{
		TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Shanghai")
	}
);

RecurringJob.AddOrUpdate(
	nameof(PerMinuteJobHandler),
	(PerMinuteJobHandler handler) => handler.ExecuteAsync(),
	"0 */1 * * * *",
	new RecurringJobOptions
	{
		TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Shanghai")
	}
);

RecurringJob.AddOrUpdate(
	nameof(PerHourJobHandler),
	(PerHourJobHandler handler) => handler.ExecuteAsync(),
	"0 0 */1 * * *",
	new RecurringJobOptions
	{
		TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Shanghai")
	}
);

await app.RunAsync().ConfigureAwait(false);
