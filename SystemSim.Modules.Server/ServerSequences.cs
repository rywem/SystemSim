using SystemSim.Core;

namespace SystemSim.Modules.Server;

/// <summary>
/// Server-flavored content: full request lifecycles, scheduled jobs,
/// transactions, queue batches, GC events, circuit-breaker traces — plus
/// standalone one-liners (pool stats, heartbeats, dns, etc.).
/// </summary>
public static class ServerSequences
{
    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Full HTTP request lifecycle on the server.</summary>
    public static IEnumerable<LogEntry> HttpRequest()
    {
        var ep       = RandomData.Endpoints.Pick();
        var reqId    = RandomData.ShortId();
        var traceId  = RandomData.Hex(16);
        var clientIp = RandomData.Ip();
        var ua       = RandomData.UserAgents.Pick();
        var handler  = ep.Split('/').Last().Replace("{id}", "ById") + "Handler";
        var totalMs  = RandomData.RandomInt(18, 380);
        var dbMs     = RandomData.RandomInt(2, Math.Max(3, totalMs / 3));
        var cacheHit = RandomData.Chance(0.6);
        var status   = RandomData.Chance(0.97) ? "[green]200[/]" : "[yellow]304[/]";
        var size     = RandomData.RandomInt(180, 24_000);
        var table    = RandomData.Tables.Pick();
        var rows     = RandomData.RandomInt(1, 250);

        yield return LogEntry.Debug("kestrel",
            $"accepted connection from [grey]{clientIp}[/]  [grey]ua=\"{ua}\"[/]",
            delayAfter: RandomData.RandomInt(20, 80));

        yield return LogEntry.Info("kestrel",
            $"→ {Palette.Cold(ep)}  [grey]req_id=r_{reqId} trace={traceId[..12]}[/]",
            delayAfter: RandomData.RandomInt(15, 60));

        yield return LogEntry.Trace("routing",
            $"matched route to {Palette.Cold(handler)}",
            delayAfter: RandomData.RandomInt(5, 25));

        yield return LogEntry.Debug("auth",
            $"validated bearer token  principal={Palette.Hot($"user-{RandomData.RandomInt(1000, 9999)}")}",
            delayAfter: RandomData.RandomInt(8, 40));

        if (cacheHit)
        {
            yield return LogEntry.Debug("cache",
                $"hit  key={Palette.Cold($"{table.ToLowerInvariant()}:{RandomData.Hex(10)}")}",
                delayAfter: RandomData.RandomInt(2, 12));
        }
        else
        {
            yield return LogEntry.Debug("cache",
                $"miss key={Palette.Cold($"{table.ToLowerInvariant()}:{RandomData.Hex(10)}")} — falling back to db",
                delayAfter: RandomData.RandomInt(5, 25));

            yield return LogEntry.Debug("db",
                $"SELECT from {Palette.Cold(table)} ({Palette.Hot($"{rows}")} rows, {Palette.Hot($"{dbMs}ms")})",
                delayAfter: RandomData.RandomInt(10, 50));

            yield return LogEntry.Trace("cache",
                $"populated key={Palette.Cold($"{table.ToLowerInvariant()}:{RandomData.Hex(10)}")} ttl={Palette.Hot("300s")}",
                delayAfter: RandomData.RandomInt(2, 10));
        }

        yield return LogEntry.Info("kestrel",
            $"← {Palette.Cold(ep)} {status} [grey]({totalMs}ms, {size}B) req_id=r_{reqId}[/]",
            delayAfter: RandomData.RandomInt(50, 220));
    }

    /// <summary>HTTP request that fails partway through and recovers.</summary>
    public static IEnumerable<LogEntry> HttpRequestWithRetry()
    {
        var ep    = RandomData.Endpoints.Pick();
        var reqId = RandomData.ShortId();

        yield return LogEntry.Info("kestrel",
            $"→ {Palette.Cold(ep)}  [grey]req_id=r_{reqId}[/]",
            delayAfter: RandomData.RandomInt(40, 120));

        yield return LogEntry.Warn("db",
            $"transient failure on {Palette.Cold(RandomData.Tables.Pick())}: connection reset — retrying (1/3)",
            delayAfter: RandomData.RandomInt(120, 400));

        yield return LogEntry.Debug("polly",
            $"retry policy fired, backoff={Palette.Hot($"{RandomData.RandomInt(100, 800)}ms")}",
            delayAfter: RandomData.RandomInt(100, 300));

        yield return LogEntry.Info("db",
            $"retry succeeded after {Palette.Hot($"{RandomData.RandomInt(2, 3)}")} attempts",
            delayAfter: RandomData.RandomInt(20, 60));

        yield return LogEntry.Info("kestrel",
            $"← {Palette.Cold(ep)} [green]200[/] [grey]({RandomData.RandomInt(400, 1200)}ms) req_id=r_{reqId}[/]",
            delayAfter: RandomData.RandomInt(40, 120));
    }

    /// <summary>HTTP request that ultimately fails.</summary>
    public static IEnumerable<LogEntry> HttpRequestFailed()
    {
        var ep    = RandomData.Endpoints.Pick();
        var reqId = RandomData.ShortId();

        yield return LogEntry.Info("kestrel",
            $"→ {Palette.Cold(ep)}  [grey]req_id=r_{reqId}[/]",
            delayAfter: RandomData.RandomInt(80, 200));

        yield return LogEntry.Warn("db",
            $"timeout waiting for connection from pool ({Palette.Hot("30000ms")})",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Error("handler",
            $"unhandled [red]SqlException[/]: connection timeout — request will be aborted",
            delayAfter: RandomData.RandomInt(20, 80));

        yield return LogEntry.Info("kestrel",
            $"← {Palette.Cold(ep)} [red]503[/] [grey]({RandomData.RandomInt(30_000, 31_000)}ms) req_id=r_{reqId}[/]",
            delayAfter: RandomData.RandomInt(60, 160));
    }

    /// <summary>Scheduled job lifecycle from dispatch to completion.</summary>
    public static IEnumerable<LogEntry> ScheduledJob()
    {
        var job    = RandomData.JobNames.Pick();
        var jobId  = RandomData.ShortId();
        var worker = RandomData.Hosts.Pick();
        var items  = RandomData.RandomInt(50, 8_000);
        var durMs  = RandomData.RandomInt(200, 4_500);

        yield return LogEntry.Info("scheduler",
            $"dispatching {Palette.Cold(job)}  [grey]job_id=j_{jobId}[/] to {Palette.Cold(worker)}",
            delayAfter: RandomData.RandomInt(30, 100));

        yield return LogEntry.Debug("worker",
            $"picked up {Palette.Cold(job)} from queue {Palette.Cold(RandomData.QueueNames.Pick())}",
            delayAfter: RandomData.RandomInt(50, 150));

        yield return LogEntry.Info("worker",
            $"processing {Palette.Hot($"{items}")} items",
            delayAfter: RandomData.RandomInt(200, 600));

        yield return LogEntry.Trace("worker",
            $"progress {Palette.Hot($"{items / 2}/{items}")} ({Palette.Hot("50%")})",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Info("worker",
            $"completed {Palette.Cold(job)} in {Palette.Hot($"{durMs}ms")}  [grey]job_id=j_{jobId}[/]",
            delayAfter: RandomData.RandomInt(40, 140));

        yield return LogEntry.Debug("scheduler",
            $"job {Palette.Cold(job)} acknowledged — next run in {Palette.Hot($"{RandomData.RandomInt(15, 120)}min")}",
            delayAfter: RandomData.RandomInt(40, 120));
    }

    /// <summary>Database transaction with multiple statements.</summary>
    public static IEnumerable<LogEntry> DbTransaction()
    {
        var txId = RandomData.ShortId();
        var t1   = RandomData.Tables.Pick();
        var t2   = RandomData.Tables.Pick();

        yield return LogEntry.Debug("db",
            $"BEGIN TRAN  [grey]tx={txId}[/]",
            delayAfter: RandomData.RandomInt(5, 20));

        yield return LogEntry.Trace("db",
            $"INSERT into {Palette.Cold(t1)} ({Palette.Hot($"{RandomData.RandomInt(1, 12)}")} rows)",
            delayAfter: RandomData.RandomInt(10, 40));

        yield return LogEntry.Trace("db",
            $"UPDATE {Palette.Cold(t2)} ({Palette.Hot($"{RandomData.RandomInt(1, 8)}")} rows)",
            delayAfter: RandomData.RandomInt(10, 40));

        yield return LogEntry.Debug("db",
            $"COMMIT  [grey]tx={txId} duration={RandomData.RandomInt(8, 70)}ms[/]",
            delayAfter: RandomData.RandomInt(30, 90));
    }

    /// <summary>Queue consumer processing a batch of messages.</summary>
    public static IEnumerable<LogEntry> QueueBatch()
    {
        var queue   = RandomData.QueueNames.Pick();
        var count   = RandomData.RandomInt(5, 120);
        var batchId = RandomData.ShortId();

        yield return LogEntry.Debug("queue",
            $"polling {Palette.Cold(queue)}",
            delayAfter: RandomData.RandomInt(50, 200));

        yield return LogEntry.Info("queue",
            $"received batch of {Palette.Hot($"{count}")} messages from {Palette.Cold(queue)}  [grey]batch={batchId}[/]",
            delayAfter: RandomData.RandomInt(20, 100));

        yield return LogEntry.Trace("queue",
            $"processed {Palette.Hot($"{count}")}/{Palette.Hot($"{count}")} successfully",
            delayAfter: RandomData.RandomInt(150, 600));

        yield return LogEntry.Debug("queue",
            $"committed offset for {Palette.Cold(queue)}  [grey]batch={batchId}[/]",
            delayAfter: RandomData.RandomInt(20, 70));
    }

    /// <summary>Client connects, does work, disconnects.</summary>
    public static IEnumerable<LogEntry> ClientSession()
    {
        var clientId = RandomData.CorrelationId()[..12];
        var ip       = RandomData.Ip();
        var country  = RandomData.CountryCodes.Pick();
        var duration = RandomData.RandomInt(30, 1800);
        var requests = RandomData.RandomInt(3, 80);

        yield return LogEntry.Info("session",
            $"client {Palette.Cold(clientId)} connected from {Palette.Cold(ip)} [grey]({country})[/]",
            delayAfter: RandomData.RandomInt(200, 700));

        yield return LogEntry.Debug("session",
            $"client {Palette.Cold(clientId)} authenticated as {Palette.Hot($"user-{RandomData.RandomInt(1000, 9999)}")}",
            delayAfter: RandomData.RandomInt(200, 600));

        yield return LogEntry.Trace("session",
            $"client {Palette.Cold(clientId)} subscribed to {Palette.Hot($"{RandomData.RandomInt(1, 5)}")} channels",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Info("session",
            $"client {Palette.Cold(clientId)} disconnected gracefully  [grey]duration={duration}s, requests={requests}[/]",
            delayAfter: RandomData.RandomInt(80, 200));
    }

    /// <summary>GC pressure sequence — warning followed by collection.</summary>
    public static IEnumerable<LogEntry> GcPressure()
    {
        yield return LogEntry.Warn("gc",
            $"memory pressure elevated: {Palette.Hot($"{RandomData.RandomInt(78, 92)}%")} of heap in use",
            delayAfter: RandomData.RandomInt(80, 300));

        yield return LogEntry.Debug("gc",
            $"triggering gen2 collection",
            delayAfter: RandomData.RandomInt(20, 80));

        yield return LogEntry.Info("gc",
            $"gen2 complete · freed {Palette.Hot($"{RandomData.RandomInt(180, 1200)} MB")} in {Palette.Hot($"{RandomData.RandomInt(40, 220)}ms")}",
            delayAfter: RandomData.RandomInt(40, 140));
    }

    /// <summary>Circuit breaker tripping and recovering.</summary>
    public static IEnumerable<LogEntry> CircuitBreaker()
    {
        var svc = RandomData.Services.Pick();

        yield return LogEntry.Warn("polly",
            $"failure threshold reached for {Palette.Cold(svc)} — circuit [yellow]OPEN[/]",
            delayAfter: RandomData.RandomInt(100, 300));

        yield return LogEntry.Debug("polly",
            $"shedding requests to {Palette.Cold(svc)} for {Palette.Hot("30s")}",
            delayAfter: RandomData.RandomInt(800, 2000));

        yield return LogEntry.Debug("polly",
            $"probing {Palette.Cold(svc)} — circuit [yellow]HALF-OPEN[/]",
            delayAfter: RandomData.RandomInt(100, 400));

        yield return LogEntry.Info("polly",
            $"probe succeeded — circuit [green]CLOSED[/] for {Palette.Cold(svc)}",
            delayAfter: RandomData.RandomInt(60, 180));
    }

    // ─── Weighted picker ────────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (HttpRequest,          50),
        (HttpRequestWithRetry,  6),
        (HttpRequestFailed,     3),
        (ScheduledJob,         12),
        (DbTransaction,        10),
        (QueueBatch,            8),
        (ClientSession,         6),
        (GcPressure,            3),
        (CircuitBreaker,        2)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    // ─── Standalone one-liners ──────────────────────────────────────────

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Debug("pool",
                $"connections active={Palette.Hot(RandomData.RandomInt(4, 48).ToString())} idle={Palette.Hot(RandomData.RandomInt(0, 16).ToString())} waiting={Palette.Hot("0")}"),
            () => LogEntry.Trace("metrics",
                $"cpu={Palette.Hot($"{RandomData.RandomInt(5, 70)}%")} mem={Palette.Hot($"{RandomData.RandomInt(220, 4200)} MB")} threads={Palette.Hot(RandomData.RandomInt(12, 80).ToString())}"),
            () => LogEntry.Debug("cache",
                $"hit ratio {Palette.Hot($"{RandomData.RandomInt(82, 99)}%")} · keys={Palette.Hot(RandomData.RandomInt(2000, 80_000).ToString())}"),
            () => LogEntry.Trace("heartbeat",
                $"service {Palette.Cold(RandomData.Services.Pick())} → [green]ok[/]"),
            () => LogEntry.Debug("config",
                $"reloaded feature flags — {Palette.Hot($"{RandomData.RandomInt(8, 40)}")} flags active"),
            () => LogEntry.Trace("dns",
                $"resolved {Palette.Cold(RandomData.Hosts.Pick())} in {Palette.Hot($"{RandomData.RandomInt(1, 18)}ms")}"),
            () => LogEntry.Debug("telemetry",
                $"flushed {Palette.Hot(RandomData.RandomInt(50, 2000).ToString())} spans to collector"),
            () => LogEntry.Info("audit",
                $"recorded event {Palette.Cold(RandomData.Hex(8))} for principal={Palette.Hot($"user-{RandomData.RandomInt(1000, 9999)}")}"),
            () => LogEntry.Trace("scheduler",
                $"next tick in {Palette.Hot($"{RandomData.RandomInt(1, 60)}s")}"),
        };
        return picks.Pick()();
    }
}
