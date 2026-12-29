using Hangfire.Annotations;
using Hangfire.Dashboard;

namespace SampleHangfire.AppSentry.AuthorizationFilters;

public class DashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
	public bool Authorize([NotNull] DashboardContext context) => true;
}
