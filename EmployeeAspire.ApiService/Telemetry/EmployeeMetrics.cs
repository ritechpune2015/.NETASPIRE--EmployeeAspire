using System.Diagnostics.Metrics;

namespace EmployeeAspire.ApiService.Telemetry
{
    public class EmployeeMetrics
    {
        private readonly Counter<int> _requestCounter;
        private readonly Counter<int> _errorCounter;
        private readonly Histogram<double> _requestDuration;
        public EmployeeMetrics()
        {
            var meter = new Meter("EmployeeAspire.EmployeeApi");
            _requestCounter = meter.CreateCounter<int>(
                "employee.requests",
                unit: "{request}");
            _errorCounter = meter.CreateCounter<int>(
                "employee.errors",
                unit: "{error}");
            _requestDuration = meter.CreateHistogram<double>(
                "employee.request.duration",
                unit: "ms");
        }
        public void RecordRequest()
        {
            _requestCounter.Add(1);
        }
        public void RecordError()
        {
            _errorCounter.Add(1);
        }
        public void RecordDuration(double duration)
        {
            _requestDuration.Record(duration);
        }

    }
}
