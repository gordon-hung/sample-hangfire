using SampleHangfire.AppFireAndForgetJobs.JobHandlers;
using SampleHangfire.ServiceDefaults;
using Hangfire;

var builder = WebApplication.CreateBuilder(args);

// Controllers, OpenAPI and the system clock shared by the sample apps
builder.AddServiceDefaults();

// Learn more about configuring Hangfire at https://docs.hangfire.io/en/latest/
builder.Services.AddHangfire(configuration => configuration
	.UseInMemoryStorage())
	.AddHangfireServer(options => options.SchedulePollingInterval = TimeSpan.FromSeconds(15));

builder.Services.AddSingleton<EnqueueHandler>();

var app = builder.Build();

// Request pipeline with the Hangfire dashboard at /hangfire
app.UseServiceDefaults();

BackgroundJob.Enqueue(
	(EnqueueHandler handler) => handler.ExecuteAsync());

await app.RunAsync().ConfigureAwait(false);
