var builder = DistributedApplication.CreateBuilder(args);

var departmentapiService = builder.AddDotnetProject("department-api", "../DepartmentApi/DepartmentApi.csproj")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();


var apiService = builder.AddDotnetProject("employee-apiservice", "../EmployeeAspire.ApiService/EmployeeAspire.ApiService.csproj")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints()
    .WithReference(departmentapiService);


//builder.AddDotnetProject("webfrontend", "../EmployeeAspire.Web/EmployeeAspire.Web.csproj")
//    .WithExternalHttpEndpoints()
//    .WithHttpHealthCheck("/health")
//    .WithReference(apiService)
//    .WaitFor(apiService);

builder.Build().Run();
