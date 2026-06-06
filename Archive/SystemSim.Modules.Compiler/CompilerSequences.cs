using SystemSim.Core;

namespace SystemSim.Modules.Compiler;

/// <summary>
/// Compiler/build content — parsing, IR generation, optimization passes,
/// codegen, linking, tests. Signature visual: file paths and warning codes.
/// </summary>
public static class CompilerSequences
{
    // ─── Compiler-specific data pools ───────────────────────────────────

    private static readonly string[] Folders =
    {
        "src/Core", "src/Models", "src/Services", "src/Repositories",
        "src/Controllers", "src/Validators", "src/Mappers",
        "src/Auth", "src/Common", "src/Extensions", "src/Diagnostics",
        "tests/Unit", "tests/Integration"
    };

    private static readonly string[] FileNames =
    {
        "UserService.cs", "OrderRepository.cs", "AuthMiddleware.cs",
        "CacheProvider.cs", "JsonExtensions.cs", "DateRangeValidator.cs",
        "ApiClient.cs", "EventDispatcher.cs", "Settings.cs", "Logger.cs",
        "Mapper.cs", "Result.cs", "PagedList.cs", "Money.cs",
        "RetryPolicy.cs", "ConnectionPool.cs", "RequestContext.cs",
        "TokenValidator.cs", "DatabaseContext.cs", "BackgroundJob.cs"
    };

    private static readonly string[] OptPasses =
    {
        "ConstantFolding", "DeadCodeElimination", "InlineExpansion",
        "LoopUnrolling", "TailCallOptimization", "EscapeAnalysis",
        "RegisterAllocation", "PeepholeOptimization",
        "DevirtualizationPass", "BoundsCheckElimination",
        "BranchPrediction", "CommonSubexpressionElimination"
    };

    private static readonly string[] Packages =
    {
        "Microsoft.Extensions.Hosting 8.0.0",
        "Serilog 4.0.1",
        "Polly 8.4.0",
        "FluentValidation 11.9.2",
        "AutoMapper 13.0.1",
        "Microsoft.EntityFrameworkCore 8.0.10",
        "MediatR 12.4.1",
        "Refit 7.2.22",
        "Newtonsoft.Json 13.0.3",
        "Microsoft.AspNetCore.OpenApi 8.0.10"
    };

    private static readonly string[] WarningCodes =
    {
        "CS0168", "CS0219", "CS0414", "CS1591", "CS8019",
        "IDE0051", "IDE0060", "CA1822", "CA2007"
    };

    private static readonly string[] WarningMessages =
    {
        "variable declared but never used",
        "the variable is assigned but never used",
        "field is assigned but never read",
        "missing XML comment for publicly visible type",
        "unnecessary using directive",
        "member can be made static",
        "parameter is never used",
        "method could be marked static"
    };

    private static string RandomPath() =>
        $"{Folders.Pick()}/{FileNames.Pick()}";

    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Restore packages → compile → link → done.</summary>
    public static IEnumerable<LogEntry> BuildProject()
    {
        var project = new[] { "App.Core", "App.Api", "App.Worker", "App.Tests" }.Pick();
        var fileCt  = RandomData.RandomInt(40, 240);
        var totalMs = RandomData.RandomInt(800, 4_500);

        yield return LogEntry.Info("build",
            $"Build started: project {Palette.Cold(project)}",
            delayAfter: RandomData.RandomInt(60, 160));

        yield return LogEntry.Debug("restore",
            $"Restoring packages for {Palette.Cold(project)}",
            delayAfter: RandomData.RandomInt(140, 400));

        yield return LogEntry.Debug("restore",
            $"  Installed {Palette.Cold(Packages.Pick())}",
            delayAfter: RandomData.RandomInt(20, 80));

        yield return LogEntry.Debug("restore",
            $"  Installed {Palette.Cold(Packages.Pick())}",
            delayAfter: RandomData.RandomInt(20, 80));

        yield return LogEntry.Info("compile",
            $"Compiling {Palette.Hot($"{fileCt}")} source files",
            delayAfter: RandomData.RandomInt(80, 240));

        yield return LogEntry.Trace("compile",
            $"  {Palette.Cold(RandomPath())}",
            delayAfter: RandomData.RandomInt(20, 60));

        yield return LogEntry.Trace("compile",
            $"  {Palette.Cold(RandomPath())}",
            delayAfter: RandomData.RandomInt(20, 60));

        yield return LogEntry.Trace("compile",
            $"  {Palette.Cold(RandomPath())}",
            delayAfter: RandomData.RandomInt(20, 60));

        yield return LogEntry.Debug("link",
            $"Linking {Palette.Cold($"{project}.dll")}",
            delayAfter: RandomData.RandomInt(80, 240));

        yield return LogEntry.Info("build",
            $"Build succeeded — {Palette.Cold(project)} [grey]({totalMs}ms, {fileCt} files, 0 errors)[/]",
            delayAfter: RandomData.RandomInt(120, 300));
    }

    /// <summary>A run with warnings.</summary>
    public static IEnumerable<LogEntry> BuildWithWarnings()
    {
        var project = new[] { "App.Core", "App.Api", "App.Worker" }.Pick();
        var nWarn   = RandomData.RandomInt(2, 6);

        yield return LogEntry.Info("compile",
            $"Compiling {Palette.Cold(project)}",
            delayAfter: RandomData.RandomInt(140, 400));

        for (int i = 0; i < Math.Min(nWarn, 3); i++)
        {
            var file = RandomPath();
            var line = RandomData.RandomInt(8, 220);
            var col  = RandomData.RandomInt(4, 60);
            var code = WarningCodes.Pick();
            var msg  = WarningMessages.Pick();
            yield return LogEntry.Warn("compile",
                $"{file}({line},{col}): warning [yellow]{code}[/]: {msg}",
                delayAfter: RandomData.RandomInt(20, 60));
        }

        yield return LogEntry.Info("build",
            $"Build succeeded with {Palette.Hot($"{nWarn}")} warnings",
            delayAfter: RandomData.RandomInt(60, 180));
    }

    /// <summary>Run an optimization pass.</summary>
    public static IEnumerable<LogEntry> OptimizationPass()
    {
        var pass = OptPasses.Pick();
        var removed = RandomData.RandomInt(40, 4_800);

        yield return LogEntry.Debug("opt",
            $"running pass {Palette.Cold(pass)}",
            delayAfter: RandomData.RandomInt(80, 240));

        yield return LogEntry.Trace("opt",
            $"  eliminated {Palette.Hot($"{removed:N0}")} instructions",
            delayAfter: RandomData.RandomInt(40, 120));

        yield return LogEntry.Trace("opt",
            $"  pass {Palette.Cold(pass)} stable — no further changes",
            delayAfter: RandomData.RandomInt(40, 120));
    }

    /// <summary>Incremental rebuild — only changed files.</summary>
    public static IEnumerable<LogEntry> IncrementalBuild()
    {
        var changed = RandomData.RandomInt(1, 6);

        yield return LogEntry.Debug("build",
            $"detected {Palette.Hot($"{changed}")} changed files",
            delayAfter: RandomData.RandomInt(40, 120));

        for (int i = 0; i < Math.Min(changed, 3); i++)
        {
            yield return LogEntry.Trace("compile",
                $"  {Palette.Cold(RandomPath())}",
                delayAfter: RandomData.RandomInt(40, 100));
        }

        yield return LogEntry.Info("build",
            $"incremental build complete in {Palette.Hot($"{RandomData.RandomInt(80, 700)}ms")}",
            delayAfter: RandomData.RandomInt(60, 160));
    }

    /// <summary>Test run.</summary>
    public static IEnumerable<LogEntry> TestRun()
    {
        var total = RandomData.RandomInt(80, 1_200);
        var failed = RandomData.Chance(0.05) ? RandomData.RandomInt(1, 3) : 0;
        var passed = total - failed;
        var dur    = RandomData.RandomInt(400, 4_500);

        yield return LogEntry.Info("test",
            $"running {Palette.Hot($"{total}")} tests",
            delayAfter: RandomData.RandomInt(120, 320));

        yield return LogEntry.Trace("test",
            $"  category [white]Unit[/] · {Palette.Hot($"{total / 2}")} tests",
            delayAfter: RandomData.RandomInt(80, 240));

        yield return LogEntry.Trace("test",
            $"  category [white]Integration[/] · {Palette.Hot($"{total / 2}")} tests",
            delayAfter: RandomData.RandomInt(80, 240));

        if (failed > 0)
        {
            yield return LogEntry.Error("test",
                $"[red]{failed} tests failed[/] · {Palette.Hot($"{passed}")} passed · {Palette.Hot($"{dur}ms")}",
                delayAfter: RandomData.RandomInt(80, 200));
        }
        else
        {
            yield return LogEntry.Info("test",
                $"[green]all {total} tests passed[/] · {Palette.Hot($"{dur}ms")}",
                delayAfter: RandomData.RandomInt(80, 200));
        }
    }

    /// <summary>Link error then recovery.</summary>
    public static IEnumerable<LogEntry> LinkError()
    {
        var sym = $"App.Core.{new[]{"UserService","OrderRepo","CacheProvider"}.Pick()}.{new[]{"GetById","SaveAsync","Validate"}.Pick()}";

        yield return LogEntry.Error("link",
            $"unresolved external symbol [red]{sym}[/]",
            delayAfter: RandomData.RandomInt(60, 180));

        yield return LogEntry.Warn("link",
            $"hint: missing project reference to {Palette.Cold("App.Common")}",
            delayAfter: RandomData.RandomInt(80, 200));

        yield return LogEntry.Info("link",
            $"after reference fix, link succeeded",
            delayAfter: RandomData.RandomInt(60, 160));
    }

    // ─── Weighted picker ────────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (BuildProject,        30),
        (IncrementalBuild,    25),
        (BuildWithWarnings,   15),
        (OptimizationPass,    12),
        (TestRun,             15),
        (LinkError,            3)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    // ─── One-liners ─────────────────────────────────────────────────────

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Trace("compile",
                $"  {Palette.Cold(RandomPath())} ({Palette.Hot($"{RandomData.RandomInt(8, 240)}ms")})"),
            () => LogEntry.Debug("cache",
                $"hit  {Palette.Cold(RandomPath())} — no recompile needed"),
            () => LogEntry.Trace("ir",
                $"emitted {Palette.Hot(RandomData.RandomInt(120, 8_000).ToString())} IR instructions"),
            () => LogEntry.Debug("analyzer",
                $"ran [white]{new[]{"NullableReferenceTypeAnalyzer","UnusedUsingAnalyzer","StyleAnalyzer"}.Pick()}[/] — {Palette.Hot(RandomData.RandomInt(0, 6).ToString())} diagnostics"),
            () => LogEntry.Trace("restore",
                $"resolved {Palette.Cold(Packages.Pick())}"),
            () => LogEntry.Debug("stats",
                $"sources={Palette.Hot(RandomData.RandomInt(80, 480).ToString())} loc={Palette.Hot(RandomData.RandomInt(8_000, 240_000).ToString())} build_dir={Palette.Hot($"{RandomData.RandomInt(40, 800)} MB")}")
        };
        return picks.Pick()();
    }
}
