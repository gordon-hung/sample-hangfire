using System.Linq.Expressions;
using Hangfire;

namespace SampleHangfire.ServiceDefaults;

/// <summary>
/// Recurring job registration for the apps that demonstrate something else. SampleHangfire.AppRecurringJobs shows every step.
/// </summary>
public static class RecurringJobDefaults
{
	/// <summary>
	/// Adds or updates a recurring job that is named after its handler class.
	/// </summary>
	public static void AddOrUpdate<THandler>(Expression<Func<THandler, Task>> methodCall, string cronExpression)
		=> RecurringJob.AddOrUpdate(
			typeof(THandler).Name,
			methodCall,
			cronExpression,
			new RecurringJobOptions
			{
				TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Shanghai")
			});
}
