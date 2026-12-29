using Hangfire.Annotations;
using Hangfire.Dashboard;

namespace SampleHangfire.AppOpenTelemetry.AuthorizationFilters;

public class DashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
	public bool Authorize([NotNull] DashboardContext context) => true;
}
