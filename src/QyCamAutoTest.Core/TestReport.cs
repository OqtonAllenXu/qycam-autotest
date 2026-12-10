namespace QyCamAutoTest.Core;

/// <summary>单个测试步骤的执行结果。</summary>
public enum TestOutcome
{
    Passed,
    Failed,
    Skipped,
    Warning,
}

/// <summary>一个测试步骤的记录，对应 QY CAM 自动化流程里的一步操作。</summary>
public sealed record TestStepResult(
    int StepNumber,
    string Name,
    TestOutcome Outcome,
    string? Message = null,
    TimeSpan? Duration = null);

/// <summary>一次测试运行的汇总报告。</summary>
public sealed class TestReport
{
    private readonly List<TestStepResult> _steps = new();

    public TestReport(string suiteName)
    {
        SuiteName = suiteName;
    }

    public string SuiteName { get; }

    public IReadOnlyList<TestStepResult> Steps => _steps;

    public void Add(TestStepResult step) => _steps.Add(step);

    public int PassedCount => _steps.Count(s => s.Outcome == TestOutcome.Passed);

    public int FailedCount => _steps.Count(s => s.Outcome == TestOutcome.Failed);

    public int WarningCount => _steps.Count(s => s.Outcome == TestOutcome.Warning);

    public int SkippedCount => _steps.Count(s => s.Outcome == TestOutcome.Skipped);

    /// <summary>只要没有失败步骤，整次运行就算通过。</summary>
    public bool IsSuccess => FailedCount == 0;

    public TimeSpan TotalDuration =>
        TimeSpan.FromTicks(_steps.Where(s => s.Duration.HasValue).Sum(s => s.Duration!.Value.Ticks));

    /// <summary>控制台用的单行摘要，例如「通过 6 / 失败 0 / 警告 1」。</summary>
    public string ToSummaryLine() =>
        $"通过 {PassedCount} / 失败 {FailedCount} / 警告 {WarningCount} / 跳过 {SkippedCount}";
}
