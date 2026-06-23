var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Root route
app.MapGet("/", () => Results.Json(new {
    app = "backend",
    environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
    message = "Backend is running"
}));

// Health check — used by k8s readinessProbe and livenessProbe
app.MapGet("/health", () => Results.Json(new {
    status = "healthy",
    rdsHost = Environment.GetEnvironmentVariable("RDS_HOST") ?? "not set",
    esHost  = Environment.GetEnvironmentVariable("ELASTICSEARCH_HOST") ?? "not set"
}));

// Test env vars are loaded from ConfigMap + Secret
app.MapGet("/config", () => Results.Json(new {
    rdsHost     = Environment.GetEnvironmentVariable("RDS_HOST"),
    rdsDatabase = Environment.GetEnvironmentVariable("RDS_DATABASE"),
    esHost      = Environment.GetEnvironmentVariable("ELASTICSEARCH_HOST"),
    s3Bucket    = Environment.GetEnvironmentVariable("S3_BUCKET_NAME"),
    nodeEnv     = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
}));

app.Run();
