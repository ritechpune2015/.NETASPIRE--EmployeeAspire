using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace EmployeeAspire.ApiService.HeathChecks
{
    public class DepartmentApiHealthCheck: IHealthCheck
{
    private readonly IHttpClientFactory _httpClientFactory;
        public DepartmentApiHealthCheck(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var client = _httpClientFactory
                    .CreateClient("DepartmentApi");

                var response = await client.GetAsync(
                    "http://department-api/health",
                    cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    return HealthCheckResult.Healthy(
                        "Department API is available");
                }

                return HealthCheckResult.Unhealthy(
                    "Department API returned an unsuccessful response");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy(
                    "Department API is unavailable",
                    ex);
            }
        }

    }
}
