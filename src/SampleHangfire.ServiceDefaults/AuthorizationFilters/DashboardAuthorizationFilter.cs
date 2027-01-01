using Hangfire.Annotations;
using Hangfire.Dashboard;

namespace SampleHangfire.ServiceDefaults.AuthorizationFilters;

/// <summary>
/// Opens the dashboard to everyone. SampleHangfire.AppAuthorization shows how to protect it.
/// </summary>
public class DashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
	public bool Authorize([NotNull] DashboardContext context) => true;
}
