namespace SystemSim.Core;

/// <summary>
/// Central source of pseudo-random values plus large pools of plausible-looking
/// identifiers (hosts, services, endpoints, etc.) that the scenarios pull from.
/// Bigger pools = less repetition = more convincing live output.
/// </summary>
public static class RandomData
{
    public static readonly Random Rng = new();

    public static readonly string[] Modules =
    {
        "System.Net.Http", "System.Text.Json", "System.Security.Cryptography",
        "Microsoft.Extensions.Hosting", "Microsoft.Extensions.Configuration",
        "Microsoft.Extensions.DependencyInjection", "Microsoft.Extensions.Logging",
        "Microsoft.Extensions.Caching.Memory", "Microsoft.Extensions.Options",
        "Microsoft.Extensions.Http.Polly",
        "Polly.Retry", "Polly.CircuitBreaker", "Polly.Timeout",
        "Serilog.Sinks.Console", "Serilog.Sinks.File", "Serilog.Enrichers.Environment",
        "OpenTelemetry.Trace", "OpenTelemetry.Metrics", "OpenTelemetry.Logs",
        "Azure.Identity", "Azure.Storage.Blobs", "Azure.Messaging.ServiceBus",
        "Microsoft.Data.SqlClient", "Microsoft.EntityFrameworkCore",
        "StackExchange.Redis", "Confluent.Kafka", "RabbitMQ.Client",
        "Grpc.Net.Client", "Grpc.AspNetCore.Server",
        "MessagePack", "MediatR", "FluentValidation", "AutoMapper",
        "Quartz", "Hangfire.Core", "MassTransit",
        "Refit", "Flurl.Http", "Dapper"
    };

    public static readonly string[] Services =
    {
        "auth-gateway", "session-store", "rate-limiter", "metrics-collector",
        "job-dispatcher", "notification-bus", "cache-layer", "search-index",
        "object-store", "config-service", "scheduler", "telemetry-agent",
        "audit-log", "feature-flags", "webhook-relay", "file-processor",
        "report-builder", "email-sender", "sms-gateway", "push-notifier",
        "billing-engine", "inventory-tracker", "geocode-service", "image-resizer",
        "pdf-renderer", "queue-consumer", "stream-processor", "data-validator",
        "graph-resolver", "csv-importer", "xml-parser", "backup-agent"
    };

    public static readonly string[] Hosts =
    {
        "node-01.cluster.local", "node-02.cluster.local", "node-03.cluster.local",
        "node-04.cluster.local", "node-05.cluster.local",
        "edge-gw-a.internal", "edge-gw-b.internal", "edge-gw-c.internal",
        "primary-db.internal", "replica-db-1.internal", "replica-db-2.internal",
        "cache-primary.internal", "cache-replica.internal",
        "worker-pool-01", "worker-pool-02", "worker-pool-03",
        "worker-pool-04", "worker-pool-05", "worker-pool-06",
        "ingress-01.internal", "ingress-02.internal",
        "queue-broker-a.internal", "queue-broker-b.internal",
        "lb-east-01", "lb-east-02", "lb-west-01", "lb-west-02"
    };

    public static readonly string[] Endpoints =
    {
        "GET  /api/health",
        "GET  /api/version",
        "GET  /api/status",
        "GET  /api/users/me",
        "GET  /api/users/{id}",
        "POST /api/users",
        "PUT  /api/users/{id}",
        "DELETE /api/users/{id}",
        "POST /api/sessions",
        "DELETE /api/sessions/current",
        "POST /api/auth/login",
        "POST /api/auth/refresh",
        "POST /api/auth/logout",
        "GET  /api/items",
        "GET  /api/items/{id}",
        "POST /api/items",
        "PUT  /api/items/{id}",
        "DELETE /api/items/{id}",
        "GET  /api/items/{id}/history",
        "POST /api/items/bulk",
        "GET  /api/orders",
        "POST /api/orders",
        "GET  /api/orders/{id}",
        "POST /api/orders/{id}/cancel",
        "GET  /api/reports/daily",
        "GET  /api/reports/weekly",
        "POST /api/reports/custom",
        "GET  /api/reports/{id}/download",
        "POST /api/jobs/enqueue",
        "GET  /api/jobs/{id}",
        "POST /api/jobs/{id}/cancel",
        "GET  /api/jobs/queue",
        "POST /api/files/upload",
        "GET  /api/files/{id}",
        "POST /api/files/{id}/process",
        "GET  /api/search",
        "POST /api/search/index",
        "GET  /api/notifications",
        "POST /api/notifications/mark-read",
        "GET  /api/settings",
        "PUT  /api/settings",
        "GET  /api/feature-flags",
        "POST /api/webhooks",
        "GET  /api/audit/events"
    };

    public static readonly string[] JobNames =
    {
        "daily-rollup", "weekly-rollup", "monthly-rollup",
        "cache-warmup", "cache-eviction", "cache-rebuild",
        "session-sweep", "session-extend", "session-archive",
        "report-generation", "report-export", "report-cleanup",
        "index-compaction", "index-rebuild", "index-optimize",
        "telemetry-flush", "metrics-aggregate", "log-shipper",
        "backup-snapshot", "backup-verify", "backup-prune",
        "file-cleanup", "thumbnail-generate", "manifest-refresh",
        "webhook-dispatch", "email-digest", "notification-batch",
        "subscription-renew", "invoice-generate", "audit-archive",
        "stale-record-purge", "orphan-cleanup", "schema-migrate"
    };

    public static readonly string[] Tables =
    {
        "Users", "Sessions", "Items", "Orders", "OrderLines",
        "Invoices", "Payments", "AuditEvents", "Notifications",
        "Files", "FileMetadata", "Tags", "Categories",
        "Subscriptions", "FeatureFlags", "Settings", "Webhooks"
    };

    public static readonly string[] QueueNames =
    {
        "jobs.high", "jobs.normal", "jobs.low",
        "events.audit", "events.notifications",
        "ingest.uploads", "ingest.webhooks",
        "outbound.email", "outbound.sms", "outbound.push"
    };

    public static readonly string[] Files =
    {
        "report-q1.pdf", "invoice-{n}.pdf", "export-{n}.csv",
        "manifest.json", "snapshot-{n}.tar.gz", "backup-{n}.bak",
        "upload-{n}.bin", "thumb-{n}.webp", "avatar-{n}.png"
    };

    public static readonly string[] HttpMethods =
    {
        "GET", "POST", "PUT", "PATCH", "DELETE"
    };

    public static readonly string[] UserAgents =
    {
        "AppClient/3.2.1 (.NET 8.0; Windows)",
        "AppClient/3.2.1 (.NET 8.0; Linux)",
        "AppClient/3.2.0 (.NET 8.0; macOS)",
        "Mozilla/5.0 SDKClient/2.4",
        "internal-worker/1.0",
        "scheduler/4.1.2"
    };

    public static readonly string[] CountryCodes =
    {
        "US", "GB", "DE", "FR", "CA", "AU", "JP", "BR", "IN", "MX", "NL", "SE"
    };

    public static T Pick<T>(this T[] arr) => arr[Rng.Next(arr.Length)];

    public static string Hex(int len)
    {
        const string chars = "0123456789abcdef";
        return string.Create(len, Rng, (span, rng) =>
        {
            for (int i = 0; i < span.Length; i++) span[i] = chars[rng.Next(chars.Length)];
        });
    }

    public static string CorrelationId() => $"{Hex(8)}-{Hex(4)}-{Hex(4)}-{Hex(12)}";

    public static string ShortId(int len = 8) => Hex(len);

    public static string Ip() =>
        $"{Rng.Next(10, 240)}.{Rng.Next(0, 256)}.{Rng.Next(0, 256)}.{Rng.Next(1, 255)}";

    public static int RandomInt(int min, int max) => Rng.Next(min, max);

    public static double RandomDouble() => Rng.NextDouble();

    public static bool Chance(double pTrue) => Rng.NextDouble() < pTrue;

    public static Task DelayJitter(int minMs, int maxMs) =>
        Task.Delay(Rng.Next(minMs, maxMs));

    /// <summary>
    /// Substitutes a placeholder like {n} or {id} with a small random number/hex.
    /// </summary>
    public static string Fill(string template) =>
        template
            .Replace("{n}",  Rng.Next(1, 10_000).ToString())
            .Replace("{id}", Hex(8));
}
