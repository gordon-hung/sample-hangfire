using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SampleHangfire.ServiceDefaults.AuthorizationFilters;

namespace SampleHangfire.ServiceDefaults;

/// <summary>
/// Web API plumbing shared by the sample apps. The Hangfire storage, server and jobs stay in the Program.cs of each app.
/// </summary>
public static class ServiceDefaultsExtensions
{
	/// <summary>
	/// Adds controllers, OpenAPI and the system clock.
	/// </summary>
	public static WebApplicationBuilder AddServiceDefaults(this WebApplicationBuilder builder)
	{
		builder.Services.AddControllers();

		// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
		builder.Services.AddOpenApi();

		builder.Services.AddSingleton(TimeProvider.System);

		return builder;
	}

	/// <summary>
	/// Configures the HTTP request pipeline, with an open Hangfire dashboard at /hangfire.
	/// </summary>
	public static WebApplication UseServiceDefaults(this WebApplication app)
	{
		if (app.Environment.IsDevelopment())
		{
			app.MapOpenApi();
		}

		app.UseHttpsRedirection();

		app.UseAuthentication();

		app.UseAuthorization();

		app.UseHangfireDashboard("/hangfire", new DashboardOptions
		{
			Authorization =
			[
				new DashboardAuthorizationFilter()
			],
			IsReadOnlyFunc = (context) => false
		});

		app.MapControllers();

		return app;
	}
}
