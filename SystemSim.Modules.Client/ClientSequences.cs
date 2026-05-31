using SystemSim.Core;

namespace SystemSim.Modules.Client;

/// <summary>
/// Client-flavored content: chained sequences (multi-step traces that share
/// a correlation id) plus standalone one-liners interleaved between them.
/// </summary>
public static class ClientSequences
{
    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Client makes an API call, gets a response, applies it locally.</summary>
    public static IEnumerable<LogEntry> ApiCall()
    {
        var ep    = RandomData.Endpoints.Pick();
        var corr  = RandomData.ShortId();
        var hit   = RandomData.Chance(0.5);
        var ms    = RandomData.RandomInt(40, 320);
        var bytes = RandomData.RandomInt(220, 18_000);

        if (hit)
        {
            yield return LogEntry.Debug("cache",
                $"hit  key={Palette.Cold($"req:{RandomData.Hex(10)}")} — skipping network",
                delayAfter: RandomData.RandomInt(5, 30));

            yield return LogEntry.Trace("ui",
                $"rendered from cache in {Palette.Hot($"{RandomData.RandomInt(2, 14)}ms")}",
                delayAfter: RandomData.RandomInt(20, 80));
        }
        else
        {
            yield return LogEntry.Debug("http",
                $"→ {Palette.Cold(ep)}  [grey]corr={corr}[/]",
                delayAfter: RandomData.RandomInt(15, 60));

            yield return LogEntry.Trace("http",
                $"awaiting response from server",
                delayAfter: ms);

            yield return LogEntry.Info("http",
                $"← {Palette.Cold(ep)} [green]200[/] [grey]({ms}ms, {bytes}B) corr={corr}[/]",
                delayAfter: RandomData.RandomInt(10, 40));

            yield return LogEntry.Debug("cache",
                $"stored response key={Palette.Cold($"req:{RandomData.Hex(10)}")} ttl={Palette.Hot("60s")}",
                delayAfter: RandomData.RandomInt(5, 20));

            yield return LogEntry.Trace("ui",
                $"updated view in {Palette.Hot($"{RandomData.RandomInt(8, 40)}ms")}",
                delayAfter: RandomData.RandomInt(30, 120));
        }
    }

    /// <summary>Client uploads a file in chunks.</summary>
    public static IEnumerable<LogEntry> FileUpload()
    {
        var file   = RandomData.Fill(RandomData.Files.Pick());
        var sizeMb = RandomData.RandomInt(2, 48);
        var chunks = Math.Max(2, sizeMb / 2);
        var corr   = RandomData.ShortId();

        yield return LogEntry.Info("upload",
            $"starting upload of {Palette.Cold(file)} ({Palette.Hot($"{sizeMb} MB")}, {Palette.Hot($"{chunks}")} chunks)  [grey]corr={corr}[/]",
            delayAfter: RandomData.RandomInt(100, 300));

        yield return LogEntry.Debug("upload",
            $"sent chunk {Palette.Hot($"{chunks / 2}/{chunks}")} ({Palette.Hot("50%")})",
            delayAfter: RandomData.RandomInt(200, 700));

        yield return LogEntry.Debug("upload",
            $"sent chunk {Palette.Hot($"{chunks}/{chunks}")} ({Palette.Hot("100%")})",
            delayAfter: RandomData.RandomInt(100, 300));

        yield return LogEntry.Info("upload",
            $"server confirmed {Palette.Cold(file)} — id={Palette.Cold(RandomData.Hex(12))}",
            delayAfter: RandomData.RandomInt(50, 150));
    }

    /// <summary>Client receives a server push / event subscription notification.</summary>
    public static IEnumerable<LogEntry> PushNotification()
    {
        var channel = RandomData.QueueNames.Pick();
        var eventId = RandomData.ShortId();

        yield return LogEntry.Trace("subscriber",
            $"received frame on {Palette.Cold(channel)}  [grey]evt={eventId}[/]",
            delayAfter: RandomData.RandomInt(10, 40));

        yield return LogEntry.Debug("subscriber",
            $"decoded event type={Palette.Cold("EntityUpdated")}  entity={Palette.Cold(RandomData.Tables.Pick())}",
            delayAfter: RandomData.RandomInt(5, 25));

        yield return LogEntry.Info("ui",
            $"refreshed affected view in {Palette.Hot($"{RandomData.RandomInt(4, 30)}ms")}",
            delayAfter: RandomData.RandomInt(40, 140));
    }

    /// <summary>Client loses connection, reconnects, catches up.</summary>
    public static IEnumerable<LogEntry> Reconnect()
    {
        yield return LogEntry.Warn("session",
            $"keepalive missed — connection considered stale",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("session",
            $"attempting reconnect (attempt {Palette.Hot("1")}/{Palette.Hot("5")})",
            delayAfter: RandomData.RandomInt(400, 900));

        yield return LogEntry.Info("session",
            $"reconnected — session restored, resuming from last offset",
            delayAfter: RandomData.RandomInt(80, 240));

        yield return LogEntry.Trace("sync",
            $"requesting catch-up batch since {Palette.Hot("seq:" + RandomData.RandomInt(10_000, 99_999))}",
            delayAfter: RandomData.RandomInt(40, 120));

        yield return LogEntry.Debug("sync",
            $"applied {Palette.Hot($"{RandomData.RandomInt(3, 80)}")} missed updates",
            delayAfter: RandomData.RandomInt(60, 200));
    }

    /// <summary>Client performs a background sync.</summary>
    public static IEnumerable<LogEntry> BackgroundSync()
    {
        var corr  = RandomData.ShortId();
        var items = RandomData.RandomInt(20, 600);

        yield return LogEntry.Debug("sync",
            $"starting background sync  [grey]corr={corr}[/]",
            delayAfter: RandomData.RandomInt(80, 200));

        yield return LogEntry.Trace("sync",
            $"fetched delta manifest — {Palette.Hot($"{items}")} records to consider",
            delayAfter: RandomData.RandomInt(120, 400));

        yield return LogEntry.Info("sync",
            $"applied {Palette.Hot($"{items}")} updates to local store in {Palette.Hot($"{RandomData.RandomInt(80, 600)}ms")}",
            delayAfter: RandomData.RandomInt(40, 140));

        yield return LogEntry.Debug("metrics",
            $"reported sync latency to telemetry collector",
            delayAfter: RandomData.RandomInt(30, 100));
    }

    /// <summary>User-initiated UI action: click → validate → call → result.</summary>
    public static IEnumerable<LogEntry> UserAction()
    {
        var action = new[] { "Save", "Delete", "Refresh", "Export", "Submit", "Search" }.Pick();
        var ms     = RandomData.RandomInt(40, 280);

        yield return LogEntry.Debug("ui",
            $"user invoked action {Palette.Cold(action)}",
            delayAfter: RandomData.RandomInt(10, 40));

        yield return LogEntry.Trace("ui",
            $"validating form state",
            delayAfter: RandomData.RandomInt(5, 20));

        yield return LogEntry.Debug("http",
            $"dispatching request for {Palette.Cold(action)}",
            delayAfter: ms);

        yield return LogEntry.Info("ui",
            $"{Palette.Cold(action)} completed successfully [grey]({ms}ms)[/]",
            delayAfter: RandomData.RandomInt(40, 140));
    }

    // ─── Weighted picker ────────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (ApiCall,           50),
        (UserAction,        15),
        (BackgroundSync,    10),
        (PushNotification,  12),
        (FileUpload,         6),
        (Reconnect,          7)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    // ─── Standalone one-liners ──────────────────────────────────────────

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Trace("heartbeat",
                $"ping → server  rtt={Palette.Hot($"{RandomData.RandomInt(4, 60)}ms")}"),
            () => LogEntry.Debug("cache",
                $"local cache size={Palette.Hot($"{RandomData.RandomInt(20, 800)} KB")} entries={Palette.Hot(RandomData.RandomInt(10, 500).ToString())}"),
            () => LogEntry.Trace("ui",
                $"frame rendered in {Palette.Hot($"{RandomData.RandomInt(4, 32)}ms")}"),
            () => LogEntry.Debug("session",
                $"token expires in {Palette.Hot($"{RandomData.RandomInt(5, 60)} min")} — refresh scheduled"),
            () => LogEntry.Trace("metrics",
                $"flushed {Palette.Hot(RandomData.RandomInt(8, 200).ToString())} client events"),
            () => LogEntry.Debug("worker",
                $"background task {Palette.Cold(RandomData.JobNames.Pick())} finished in {Palette.Hot($"{RandomData.RandomInt(20, 800)}ms")}"),
            () => LogEntry.Trace("net",
                $"link quality={Palette.Hot($"{RandomData.RandomInt(82, 100)}%")} jitter={Palette.Hot($"{RandomData.RandomInt(1, 14)}ms")}")
        };
        return picks.Pick()();
    }
}
