using Hangfire.Annotations;
using Hangfire.Dashboard;

namespace SampleHangfire.AppRecurringJobs.AuthorizationFilters;

public class DashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
	public bool Authorize([NotNull] DashboardContext context) => true;
}
