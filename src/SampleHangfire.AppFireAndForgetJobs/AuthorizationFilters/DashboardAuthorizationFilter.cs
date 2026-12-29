using Hangfire.Annotations;
using Hangfire.Dashboard;

namespace SampleHangfire.AppFireAndForgetJobs.AuthorizationFilters;

public class DashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
	public bool Authorize([NotNull] DashboardContext context) => true;
}
