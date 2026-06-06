using SystemSim.Core;

namespace SystemSim.Modules.Monitor;

/// <summary>
/// Observability/monitoring content — metric scrapes, alert lifecycles,
/// dashboards, synthetic checks, incident escalation. Signature visual:
/// metric=value pairs with thresholds.
/// </summary>
public static class MonitorSequences
{
    // ─── Monitor-specific data pools ────────────────────────────────────

    private static readonly string[] MetricNames =
    {
        "http.request.duration", "http.request.errors",
        "db.query.duration", "db.connections.active",
        "cache.hit_ratio", "queue.depth", "queue.lag",
        "cpu.usage", "memory.rss", "disk.io.read", "disk.io.write",
        "gc.pause", "thread.pool.queued",
        "kafka.consumer.lag", "redis.latency"
    };

    private static readonly string[] AlertNames =
    {
        "HighErrorRate", "SlowResponseTime", "MemoryPressure",
        "DiskFillingFast", "QueueBacklog", "CertificateExpiringSoon",
        "ReplicationLagHigh", "DroppedConnections", "OOMKilled",
        "PodCrashLooping", "SyntheticCheckFailed"
    };

    private static readonly string[] Services =
    {
        "api-gateway", "user-service", "order-service",
        "billing", "search", "notifications", "auth",
        "ingestion", "report-builder", "feature-flags"
    };

    private static readonly string[] Regions =
    {
        "us-east-1", "us-west-2", "eu-west-1", "eu-central-1",
        "ap-southeast-1", "ap-northeast-1"
    };

    private static readonly string[] SyntheticChecks =
    {
        "login-flow", "checkout-flow", "search-flow",
        "api-health", "auth-roundtrip", "report-generate"
    };

    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Threshold breach → alert fires → ack → resolved.</summary>
    public static IEnumerable<LogEntry> AlertLifecycle()
    {
        var alert  = AlertNames.Pick();
        var svc    = Services.Pick();
        var metric = MetricNames.Pick();
        var value  = RandomData.RandomInt(150, 980) / 10.0;
        var thresh = (int)(value * 0.7);
        var alertId = RandomData.ShortId();

        yield return LogEntry.Warn("evaluator",
            $"{Palette.Cold(metric)} on {Palette.Cold(svc)}={Palette.Hot($"{value:F1}")} exceeds threshold {Palette.Hot($"{thresh}")}",
            delayAfter: RandomData.RandomInt(60, 180));

        yield return LogEntry.Warn("alert",
            $"[yellow]FIRING[/] {Palette.Cold(alert)} · {Palette.Cold(svc)}  [grey]id=a_{alertId}[/]",
            delayAfter: RandomData.RandomInt(80, 240));

        yield return LogEntry.Debug("notifier",
            $"sent notification via [white]slack[/]+[white]pagerduty[/]  [grey]id=a_{alertId}[/]",
            delayAfter: RandomData.RandomInt(200, 600));

        yield return LogEntry.Info("alert",
            $"[green]ACKED[/] {Palette.Cold(alert)} by [white]oncall-user-{RandomData.RandomInt(100, 999)}[/]",
            delayAfter: RandomData.RandomInt(800, 2400));

        yield return LogEntry.Info("alert",
            $"[green]RESOLVED[/] {Palette.Cold(alert)} — {Palette.Cold(metric)} returned to nominal",
            delayAfter: RandomData.RandomInt(80, 200));
    }

    /// <summary>Incident escalates from low → high → page.</summary>
    public static IEnumerable<LogEntry> IncidentEscalation()
    {
        var alert = AlertNames.Pick();
        var svc   = Services.Pick();

        yield return LogEntry.Warn("alert",
            $"[yellow]FIRING[/] {Palette.Cold(alert)} on {Palette.Cold(svc)} severity={Palette.Hot("low")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Warn("evaluator",
            $"still firing after {Palette.Hot("5min")} — escalating severity",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Error("alert",
            $"[red]ESCALATED[/] {Palette.Cold(alert)} severity={Palette.Hot("high")} — paging on-call",
            delayAfter: RandomData.RandomInt(80, 200));

        yield return LogEntry.Info("notifier",
            $"page delivered to [white]oncall-rotation:platform[/]",
            delayAfter: RandomData.RandomInt(60, 160));
    }

    /// <summary>Dashboard refresh cycle.</summary>
    public static IEnumerable<LogEntry> DashboardRefresh()
    {
        var board  = new[] { "platform-overview", "service-latency", "infra-health", "business-kpis" }.Pick();
        var panels = RandomData.RandomInt(6, 24);

        yield return LogEntry.Debug("dash",
            $"refreshing dashboard {Palette.Cold(board)} ({Palette.Hot($"{panels}")} panels)",
            delayAfter: RandomData.RandomInt(80, 240));

        yield return LogEntry.Trace("dash",
            $"fetched {Palette.Hot($"{panels * 4}")} time series from store",
            delayAfter: RandomData.RandomInt(150, 400));

        yield return LogEntry.Debug("dash",
            $"{Palette.Cold(board)} rendered in {Palette.Hot($"{RandomData.RandomInt(80, 600)}ms")}",
            delayAfter: RandomData.RandomInt(60, 160));
    }

    /// <summary>Synthetic check (canary).</summary>
    public static IEnumerable<LogEntry> SyntheticCheck()
    {
        var check  = SyntheticChecks.Pick();
        var region = Regions.Pick();
        var ok     = RandomData.Chance(0.93);
        var ms     = RandomData.RandomInt(120, 2_400);

        yield return LogEntry.Debug("synth",
            $"running [white]{check}[/] from {Palette.Cold(region)}",
            delayAfter: ms);

        if (ok)
        {
            yield return LogEntry.Info("synth",
                $"[white]{check}[/] from {Palette.Cold(region)} → [green]PASS[/] [grey]({ms}ms)[/]",
                delayAfter: RandomData.RandomInt(40, 120));
        }
        else
        {
            yield return LogEntry.Warn("synth",
                $"[white]{check}[/] from {Palette.Cold(region)} → [red]FAIL[/] [grey]({ms}ms, http=500)[/]",
                delayAfter: RandomData.RandomInt(40, 120));
        }
    }

    /// <summary>Backfill gap detected and filled.</summary>
    public static IEnumerable<LogEntry> MetricBackfill()
    {
        var metric = MetricNames.Pick();
        var gapMin = RandomData.RandomInt(2, 30);

        yield return LogEntry.Debug("ingest",
            $"detected {Palette.Hot($"{gapMin}min")} gap in {Palette.Cold(metric)} ingestion",
            delayAfter: RandomData.RandomInt(60, 180));

        yield return LogEntry.Trace("ingest",
            $"requesting backfill from upstream",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Info("ingest",
            $"backfilled {Palette.Hot($"{gapMin * 60:N0}")} samples for {Palette.Cold(metric)}",
            delayAfter: RandomData.RandomInt(80, 200));
    }

    /// <summary>Anomaly detector firing.</summary>
    public static IEnumerable<LogEntry> AnomalyDetected()
    {
        var metric = MetricNames.Pick();
        var svc    = Services.Pick();
        var sigma  = RandomData.RandomInt(35, 75) / 10.0;

        yield return LogEntry.Trace("ml",
            $"evaluating {Palette.Cold(metric)} for {Palette.Cold(svc)}",
            delayAfter: RandomData.RandomInt(40, 120));

        yield return LogEntry.Warn("ml",
            $"anomaly detected: {Palette.Hot($"{sigma:F1}σ")} deviation on {Palette.Cold($"{svc}.{metric}")}",
            delayAfter: RandomData.RandomInt(80, 200));

        yield return LogEntry.Debug("ml",
            $"correlated with deploy event [white]{RandomData.ShortId()}[/] {Palette.Hot($"{RandomData.RandomInt(2, 40)}min")} ago",
            delayAfter: RandomData.RandomInt(60, 160));
    }

    // ─── Weighted picker ────────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (SyntheticCheck,       30),
        (DashboardRefresh,     20),
        (AlertLifecycle,       18),
        (MetricBackfill,        8),
        (AnomalyDetected,      14),
        (IncidentEscalation,    4)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    // ─── One-liners ─────────────────────────────────────────────────────

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () =>
            {
                var m = MetricNames.Pick();
                return LogEntry.Trace("scrape",
                    $"{Palette.Cold(m)}: p50={Palette.Hot($"{RandomData.RandomInt(8, 80)}ms")} p95={Palette.Hot($"{RandomData.RandomInt(80, 320)}ms")} p99={Palette.Hot($"{RandomData.RandomInt(200, 1_400)}ms")}");
            },
            () => LogEntry.Trace("scrape",
                $"scraped {Palette.Hot(RandomData.RandomInt(800, 24_000).ToString())} samples from {Palette.Hot(RandomData.RandomInt(40, 480).ToString())} targets"),
            () => LogEntry.Debug("evaluator",
                $"evaluated {Palette.Hot(RandomData.RandomInt(80, 4_000).ToString())} alert rules in {Palette.Hot($"{RandomData.RandomInt(40, 400)}ms")}"),
            () => LogEntry.Debug("uptime",
                $"{Palette.Cold(Services.Pick())} uptime={Palette.Hot($"{RandomData.RandomInt(98, 100)}.{RandomData.RandomInt(10, 99)}%")} (30d)"),
            () => LogEntry.Trace("inhibition",
                $"alert {Palette.Cold(AlertNames.Pick())} suppressed by parent {Palette.Cold(AlertNames.Pick())}"),
            () => LogEntry.Debug("ingest",
                $"ingestion rate {Palette.Hot($"{RandomData.RandomInt(80, 1_200):N0}k/s")} from {Palette.Hot(RandomData.RandomInt(120, 4_800).ToString())} sources"),
            () => LogEntry.Trace("logs",
                $"matched {Palette.Hot(RandomData.RandomInt(20, 4_000).ToString())} log lines against pattern [white]{new[]{"5xx","ConnectionReset","Timeout","DeadLetter"}.Pick()}[/]")
        };
        return picks.Pick()();
    }
}
