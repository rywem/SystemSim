using SystemSim.Core;

namespace SystemSim.Modules.Db;

/// <summary>
/// Database-engine content — query execution, transactions, locks,
/// checkpoints, vacuum, replication. Signature visual: SQL-like syntax and
/// transaction IDs.
/// </summary>
public static class DbSequences
{
    // ─── DB-specific data pools ─────────────────────────────────────────

    private static readonly string[] Tables =
    {
        "users", "sessions", "orders", "order_lines", "products",
        "invoices", "payments", "audit_events", "notifications",
        "subscriptions", "addresses", "categories", "inventory"
    };

    private static readonly string[] Indexes =
    {
        "idx_users_email", "idx_orders_created_at", "idx_orders_user_id",
        "idx_sessions_token", "idx_products_sku", "idx_audit_events_ts",
        "pk_users", "pk_orders", "uq_users_email", "fk_orders_user"
    };

    private static readonly string[] PlanNodes =
    {
        "Seq Scan", "Index Scan", "Index Only Scan", "Bitmap Heap Scan",
        "Hash Join", "Merge Join", "Nested Loop", "Sort", "Aggregate",
        "Limit", "Gather", "Parallel Seq Scan"
    };

    private static readonly string[] IsolationLevels =
    {
        "READ COMMITTED", "REPEATABLE READ", "SERIALIZABLE", "SNAPSHOT"
    };

    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Query parse → plan → execute → return rows.</summary>
    public static IEnumerable<LogEntry> QueryExecution()
    {
        var table   = Tables.Pick();
        var rows    = RandomData.RandomInt(1, 12_000);
        var planMs  = RandomData.RandomInt(1, 14);
        var execMs  = RandomData.RandomInt(2, 220);
        var qid     = RandomData.ShortId();
        var plan    = PlanNodes.Pick();
        var idx     = Indexes.Pick();

        yield return LogEntry.Trace("parser",
            $"SELECT ... FROM {Palette.Cold(table)} WHERE ...  [grey]qid={qid}[/]",
            delayAfter: RandomData.RandomInt(2, 12));

        yield return LogEntry.Debug("planner",
            $"chosen plan: {Palette.Cold(plan)} using {Palette.Cold(idx)} ({Palette.Hot($"{planMs}ms")} planning)",
            delayAfter: RandomData.RandomInt(2, 10));

        yield return LogEntry.Trace("executor",
            $"executing  [grey]qid={qid}[/]",
            delayAfter: execMs);

        yield return LogEntry.Debug("executor",
            $"returned {Palette.Hot($"{rows:N0}")} rows in {Palette.Hot($"{execMs}ms")}  [grey]qid={qid}[/]",
            delayAfter: RandomData.RandomInt(20, 80));
    }

    /// <summary>BEGIN → DML → COMMIT.</summary>
    public static IEnumerable<LogEntry> Transaction()
    {
        var txId = RandomData.ShortId();
        var iso  = IsolationLevels.Pick();
        var t1   = Tables.Pick();
        var t2   = Tables.Pick();
        var n1   = RandomData.RandomInt(1, 12);
        var n2   = RandomData.RandomInt(1, 8);

        yield return LogEntry.Debug("tx",
            $"BEGIN [white]{iso}[/]  [grey]tx={txId}[/]",
            delayAfter: RandomData.RandomInt(5, 20));

        yield return LogEntry.Trace("tx",
            $"INSERT INTO {Palette.Cold(t1)} ({Palette.Hot($"{n1}")} rows)",
            delayAfter: RandomData.RandomInt(10, 40));

        yield return LogEntry.Trace("tx",
            $"UPDATE {Palette.Cold(t2)} SET ... ({Palette.Hot($"{n2}")} rows affected)",
            delayAfter: RandomData.RandomInt(10, 40));

        yield return LogEntry.Debug("tx",
            $"COMMIT  [grey]tx={txId} wal_bytes={RandomData.RandomInt(180, 4_800)} duration={RandomData.RandomInt(8, 70)}ms[/]",
            delayAfter: RandomData.RandomInt(30, 90));
    }

    /// <summary>Lock wait → acquire → release.</summary>
    public static IEnumerable<LogEntry> LockContention()
    {
        var table = Tables.Pick();
        var waitMs = RandomData.RandomInt(120, 1_800);
        var holder = RandomData.ShortId();
        var waiter = RandomData.ShortId();

        yield return LogEntry.Debug("lock",
            $"tx [white]{waiter}[/] waiting for [white]RowExclusiveLock[/] on {Palette.Cold(table)} (held by tx [white]{holder}[/])",
            delayAfter: waitMs);

        yield return LogEntry.Trace("lock",
            $"tx [white]{holder}[/] released lock on {Palette.Cold(table)}",
            delayAfter: RandomData.RandomInt(5, 20));

        yield return LogEntry.Debug("lock",
            $"tx [white]{waiter}[/] acquired lock after {Palette.Hot($"{waitMs}ms")} wait",
            delayAfter: RandomData.RandomInt(20, 80));
    }

    /// <summary>Checkpoint flush.</summary>
    public static IEnumerable<LogEntry> Checkpoint()
    {
        var pages    = RandomData.RandomInt(4_000, 80_000);
        var walMb    = RandomData.RandomInt(40, 1_200);
        var durMs    = RandomData.RandomInt(800, 4_500);

        yield return LogEntry.Info("checkpoint",
            $"checkpoint starting — {Palette.Hot($"{pages:N0}")} dirty pages",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Trace("checkpoint",
            $"flushing buffer pool to disk",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Debug("wal",
            $"truncated WAL — freed {Palette.Hot($"{walMb} MB")}",
            delayAfter: RandomData.RandomInt(80, 200));

        yield return LogEntry.Info("checkpoint",
            $"checkpoint complete in {Palette.Hot($"{durMs}ms")}",
            delayAfter: RandomData.RandomInt(80, 200));
    }

    /// <summary>VACUUM / index maintenance.</summary>
    public static IEnumerable<LogEntry> IndexMaintenance()
    {
        var table = Tables.Pick();
        var idx   = Indexes.Pick();
        var dead  = RandomData.RandomInt(2_000, 180_000);
        var freed = RandomData.RandomInt(40, 2_400);

        yield return LogEntry.Debug("vacuum",
            $"starting VACUUM on {Palette.Cold(table)}",
            delayAfter: RandomData.RandomInt(120, 400));

        yield return LogEntry.Trace("vacuum",
            $"scanning pages — found {Palette.Hot($"{dead:N0}")} dead tuples",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Trace("vacuum",
            $"rebuilding {Palette.Cold(idx)}",
            delayAfter: RandomData.RandomInt(200, 800));

        yield return LogEntry.Info("vacuum",
            $"VACUUM {Palette.Cold(table)} complete — freed {Palette.Hot($"{freed} MB")}",
            delayAfter: RandomData.RandomInt(80, 200));
    }

    /// <summary>WAL replication to standby.</summary>
    public static IEnumerable<LogEntry> Replication()
    {
        var standby = new[] { "replica-1", "replica-2", "replica-3" }.Pick();
        var lsn     = $"0/{RandomData.Hex(8).ToUpperInvariant()}";
        var lagMs   = RandomData.RandomInt(0, 240);
        var bytes   = RandomData.RandomInt(2_000, 800_000);

        yield return LogEntry.Trace("wal-sender",
            $"shipped WAL up to LSN [white]{lsn}[/] to {Palette.Cold(standby)} ({Palette.Hot($"{bytes:N0} B")})",
            delayAfter: RandomData.RandomInt(20, 80));

        yield return LogEntry.Debug("replication",
            $"{Palette.Cold(standby)} confirmed apply at LSN [white]{lsn}[/]  lag={Palette.Hot($"{lagMs}ms")}",
            delayAfter: RandomData.RandomInt(40, 120));
    }

    /// <summary>Deadlock detection.</summary>
    public static IEnumerable<LogEntry> Deadlock()
    {
        var a = RandomData.ShortId();
        var b = RandomData.ShortId();

        yield return LogEntry.Warn("lock",
            $"deadlock detected between tx [white]{a}[/] and tx [white]{b}[/]",
            delayAfter: RandomData.RandomInt(40, 120));

        yield return LogEntry.Info("lock",
            $"aborting tx [white]{b}[/] (lower priority) — tx [white]{a}[/] proceeds",
            delayAfter: RandomData.RandomInt(20, 80));
    }

    // ─── Weighted picker ────────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (QueryExecution,    50),
        (Transaction,       20),
        (Replication,       10),
        (Checkpoint,         5),
        (IndexMaintenance,   5),
        (LockContention,     7),
        (Deadlock,           3)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    // ─── One-liners ─────────────────────────────────────────────────────

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Debug("buffer-pool",
                $"hit ratio={Palette.Hot($"{RandomData.RandomInt(88, 99)}%")} pages={Palette.Hot($"{RandomData.RandomInt(80_000, 480_000):N0}")}"),
            () => LogEntry.Trace("connections",
                $"active={Palette.Hot(RandomData.RandomInt(4, 80).ToString())} idle={Palette.Hot(RandomData.RandomInt(0, 32).ToString())} max=200"),
            () => LogEntry.Debug("stats",
                $"longest query: {Palette.Hot($"{RandomData.RandomInt(1, 14)}s")} on {Palette.Cold(Tables.Pick())}"),
            () => LogEntry.Trace("wal",
                $"current LSN 0/{Palette.Hot(RandomData.Hex(8).ToUpperInvariant())}"),
            () => LogEntry.Trace("autovacuum",
                $"next analyze on {Palette.Cold(Tables.Pick())} in {Palette.Hot($"{RandomData.RandomInt(5, 240)}min")}"),
            () => LogEntry.Debug("query-cache",
                $"plan cache: {Palette.Hot(RandomData.RandomInt(800, 12_000).ToString())} entries · evictions/min={Palette.Hot(RandomData.RandomInt(0, 80).ToString())}"),
            () => LogEntry.Trace("io",
                $"reads={Palette.Hot($"{RandomData.RandomInt(120, 8_000)}/s")} writes={Palette.Hot($"{RandomData.RandomInt(20, 2_000)}/s")}")
        };
        return picks.Pick()();
    }
}
