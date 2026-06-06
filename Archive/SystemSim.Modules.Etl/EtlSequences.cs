using SystemSim.Core;

namespace SystemSim.Modules.Etl;

/// <summary>
/// ETL pipeline content — extract → transform → load lifecycles, with their
/// own pools of source systems, target warehouses, and transformation names.
/// Signature visual: row counts and pipeline IDs.
/// </summary>
public static class EtlSequences
{
    // ─── ETL-specific data pools ────────────────────────────────────────

    private static readonly string[] Sources =
    {
        "salesforce.accounts", "salesforce.opportunities", "salesforce.contacts",
        "postgres.orders", "postgres.users", "postgres.events",
        "mysql.inventory", "mysql.products",
        "s3://raw-events/2026/", "s3://uploads/csv/",
        "kafka:user-actions", "kafka:order-stream",
        "api:stripe.charges", "api:shopify.orders",
        "ftp:partner-feeds/", "parquet:cold-storage/"
    };

    private static readonly string[] Targets =
    {
        "warehouse.fact_orders", "warehouse.fact_sessions", "warehouse.fact_events",
        "warehouse.dim_users", "warehouse.dim_products", "warehouse.dim_locations",
        "snowflake.PROD_ANALYTICS", "redshift.reporting",
        "lakehouse.bronze.events", "lakehouse.silver.users", "lakehouse.gold.metrics"
    };

    private static readonly string[] Transforms =
    {
        "normalize-emails", "deduplicate-rows", "enrich-with-geoip",
        "currency-to-usd", "pii-redaction", "schema-mapping",
        "date-standardization", "phone-normalization",
        "company-name-cleanup", "address-parsing", "join-with-dim_users"
    };

    private static readonly string[] PipelineNames =
    {
        "orders-nightly", "users-incremental", "events-streaming",
        "inventory-hourly", "sessions-rollup", "revenue-daily",
        "marketing-attribution", "product-catalog-sync"
    };

    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Full pipeline run: extract → transform → load → validate.</summary>
    public static IEnumerable<LogEntry> PipelineRun()
    {
        var pipeline = PipelineNames.Pick();
        var runId    = RandomData.ShortId();
        var source   = Sources.Pick();
        var target   = Targets.Pick();
        var total    = RandomData.RandomInt(8_000, 480_000);
        var rejected = RandomData.RandomInt(0, total / 200);
        var inserted = total - rejected;
        var dur      = RandomData.RandomInt(600, 4_500);

        yield return LogEntry.Info("scheduler",
            $"starting pipeline {Palette.Cold(pipeline)}  [grey]run_id={runId}[/]",
            delayAfter: RandomData.RandomInt(80, 200));

        yield return LogEntry.Debug("extract",
            $"opening connection to {Palette.Cold(source)}",
            delayAfter: RandomData.RandomInt(100, 300));

        yield return LogEntry.Info("extract",
            $"pulled {Palette.Hot($"{total:N0}")} rows from {Palette.Cold(source)} in {Palette.Hot($"{RandomData.RandomInt(80, 1200)}ms")}",
            delayAfter: RandomData.RandomInt(120, 300));

        yield return LogEntry.Trace("transform",
            $"applying {Palette.Cold(Transforms.Pick())}",
            delayAfter: RandomData.RandomInt(80, 250));

        yield return LogEntry.Trace("transform",
            $"applying {Palette.Cold(Transforms.Pick())}",
            delayAfter: RandomData.RandomInt(80, 250));

        if (rejected > 0)
        {
            yield return LogEntry.Warn("validate",
                $"{Palette.Hot($"{rejected:N0}")} rows rejected by quality rules — quarantined",
                delayAfter: RandomData.RandomInt(40, 120));
        }

        yield return LogEntry.Info("load",
            $"loaded {Palette.Hot($"{inserted:N0}")} rows into {Palette.Cold(target)}",
            delayAfter: RandomData.RandomInt(140, 400));

        yield return LogEntry.Info("scheduler",
            $"pipeline {Palette.Cold(pipeline)} complete  [grey]run_id={runId} duration={dur}ms[/]",
            delayAfter: RandomData.RandomInt(80, 200));
    }

    /// <summary>Incremental delta sync since last watermark.</summary>
    public static IEnumerable<LogEntry> IncrementalSync()
    {
        var pipeline = PipelineNames.Pick();
        var source   = Sources.Pick();
        var delta    = RandomData.RandomInt(50, 12_000);
        var oldWm    = $"2026-05-31T{RandomData.RandomInt(0, 24):D2}:{RandomData.RandomInt(0, 60):D2}:00Z";
        var newWm    = $"2026-05-31T{RandomData.RandomInt(0, 24):D2}:{RandomData.RandomInt(0, 60):D2}:00Z";

        yield return LogEntry.Debug("watermark",
            $"reading high-water mark for {Palette.Cold(pipeline)}: {Palette.Hot(oldWm)}",
            delayAfter: RandomData.RandomInt(40, 120));

        yield return LogEntry.Trace("extract",
            $"querying {Palette.Cold(source)} for rows since watermark",
            delayAfter: RandomData.RandomInt(150, 400));

        yield return LogEntry.Info("extract",
            $"delta = {Palette.Hot($"{delta:N0}")} rows",
            delayAfter: RandomData.RandomInt(50, 150));

        yield return LogEntry.Debug("load",
            $"upserted {Palette.Hot($"{delta:N0}")} rows  [grey]inserts={delta * 3 / 4} updates={delta / 4}[/]",
            delayAfter: RandomData.RandomInt(80, 200));

        yield return LogEntry.Info("watermark",
            $"advanced watermark to {Palette.Hot(newWm)}",
            delayAfter: RandomData.RandomInt(40, 120));
    }

    /// <summary>Schema drift detected and absorbed.</summary>
    public static IEnumerable<LogEntry> SchemaDrift()
    {
        var source  = Sources.Pick();
        var newCol  = new[] { "customer_segment", "consent_version", "experiment_arm",
                              "region_code", "tax_jurisdiction", "loyalty_tier" }.Pick();

        yield return LogEntry.Warn("schema",
            $"detected new column [yellow]{newCol}[/] in {Palette.Cold(source)} — not in destination",
            delayAfter: RandomData.RandomInt(60, 180));

        yield return LogEntry.Debug("schema",
            $"applying drift policy: [white]ADD_AS_NULLABLE[/]",
            delayAfter: RandomData.RandomInt(80, 240));

        yield return LogEntry.Info("schema",
            $"added column {Palette.Cold(newCol)} to destination schema",
            delayAfter: RandomData.RandomInt(40, 120));
    }

    /// <summary>Historical backfill.</summary>
    public static IEnumerable<LogEntry> Backfill()
    {
        var pipeline = PipelineNames.Pick();
        var batches  = RandomData.RandomInt(8, 36);
        var perBatch = RandomData.RandomInt(20_000, 250_000);
        var total    = batches * perBatch;

        yield return LogEntry.Info("backfill",
            $"starting backfill of {Palette.Cold(pipeline)} — {Palette.Hot($"{batches}")} batches × {Palette.Hot($"{perBatch:N0}")} rows",
            delayAfter: RandomData.RandomInt(120, 300));

        yield return LogEntry.Debug("backfill",
            $"batch {Palette.Hot($"{batches / 4}/{batches}")} loaded ({Palette.Hot($"{batches / 4 * perBatch:N0}")} rows so far)",
            delayAfter: RandomData.RandomInt(300, 700));

        yield return LogEntry.Debug("backfill",
            $"batch {Palette.Hot($"{batches / 2}/{batches}")} loaded — {Palette.Hot("50%")} complete",
            delayAfter: RandomData.RandomInt(300, 700));

        yield return LogEntry.Debug("backfill",
            $"batch {Palette.Hot($"{batches * 3 / 4}/{batches}")} loaded — {Palette.Hot("75%")} complete",
            delayAfter: RandomData.RandomInt(300, 700));

        yield return LogEntry.Info("backfill",
            $"backfill of {Palette.Cold(pipeline)} complete — {Palette.Hot($"{total:N0}")} rows total",
            delayAfter: RandomData.RandomInt(80, 200));
    }

    /// <summary>Data-quality validation run.</summary>
    public static IEnumerable<LogEntry> DataQualityCheck()
    {
        var target = Targets.Pick();
        var rules  = RandomData.RandomInt(12, 48);
        var passed = rules - RandomData.RandomInt(0, 3);

        yield return LogEntry.Debug("dq",
            $"running {Palette.Hot($"{rules}")} validation rules against {Palette.Cold(target)}",
            delayAfter: RandomData.RandomInt(150, 400));

        yield return LogEntry.Trace("dq",
            $"rule [white]not_null:user_id[/] → [green]passed[/]",
            delayAfter: RandomData.RandomInt(20, 80));

        yield return LogEntry.Trace("dq",
            $"rule [white]referential:order_id→orders[/] → [green]passed[/]",
            delayAfter: RandomData.RandomInt(20, 80));

        if (passed < rules)
        {
            yield return LogEntry.Warn("dq",
                $"{Palette.Hot($"{rules - passed}")} rules failed — see dq report",
                delayAfter: RandomData.RandomInt(40, 120));
        }
        else
        {
            yield return LogEntry.Info("dq",
                $"all {Palette.Hot($"{rules}")} rules passed",
                delayAfter: RandomData.RandomInt(40, 120));
        }
    }

    /// <summary>Lookup/dimension table refresh.</summary>
    public static IEnumerable<LogEntry> LookupRefresh()
    {
        var dim   = new[] { "dim_users", "dim_products", "dim_locations", "dim_currencies", "dim_categories" }.Pick();
        var rows  = RandomData.RandomInt(400, 80_000);

        yield return LogEntry.Debug("lookup",
            $"refreshing {Palette.Cold(dim)}",
            delayAfter: RandomData.RandomInt(80, 240));

        yield return LogEntry.Trace("lookup",
            $"detected {Palette.Hot($"{RandomData.RandomInt(0, 200)}")} changed rows",
            delayAfter: RandomData.RandomInt(60, 180));

        yield return LogEntry.Info("lookup",
            $"{Palette.Cold(dim)} refreshed — {Palette.Hot($"{rows:N0}")} rows  [grey]ttl=15min[/]",
            delayAfter: RandomData.RandomInt(60, 160));
    }

    // ─── Weighted picker ────────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (PipelineRun,       40),
        (IncrementalSync,   25),
        (LookupRefresh,     12),
        (DataQualityCheck,  10),
        (SchemaDrift,        5),
        (Backfill,           8)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    // ─── One-liners ─────────────────────────────────────────────────────

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Trace("metrics",
                $"throughput: {Palette.Hot($"{RandomData.RandomInt(800, 24_000):N0} rows/s")} across {Palette.Hot($"{RandomData.RandomInt(2, 12)}")} pipelines"),
            () => LogEntry.Debug("storage",
                $"compression ratio for {Palette.Cold(Targets.Pick())}: {Palette.Hot($"{RandomData.RandomInt(45, 85)}%")}"),
            () => LogEntry.Debug("scheduler",
                $"{Palette.Hot($"{RandomData.RandomInt(2, 14)}")} pipelines queued, {Palette.Hot($"{RandomData.RandomInt(0, 4)}")} running"),
            () => LogEntry.Trace("catalog",
                $"refreshed metadata for {Palette.Hot($"{RandomData.RandomInt(30, 240)}")} tables"),
            () => LogEntry.Debug("lineage",
                $"recorded {Palette.Hot(RandomData.RandomInt(8, 80).ToString())} new lineage edges"),
            () => LogEntry.Trace("partitions",
                $"created partition [white]dt=2026-05-{RandomData.RandomInt(1,31):D2}[/] in {Palette.Cold(Targets.Pick())}"),
            () => LogEntry.Debug("connector",
                $"{Palette.Cold(Sources.Pick())} connector healthy · lag={Palette.Hot($"{RandomData.RandomInt(0, 240)}s")}")
        };
        return picks.Pick()();
    }
}
