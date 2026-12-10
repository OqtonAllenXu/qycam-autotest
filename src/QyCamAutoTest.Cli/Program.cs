using QyCamAutoTest.Core;

// 这是骨架自检用的最小程序：证明「编译 -> 运行 -> 输出」链路是通的。
// 真正的 QY CAM 自动化流程后续在 Core 里逐步实现，由这里调用。

var report = new TestReport("环境自检");

var exe = QyCamPaths.FindExecutable();
report.Add(new TestStepResult(
    StepNumber: 1,
    Name: "找到 QYCAM.exe",
    Outcome: exe is null ? TestOutcome.Warning : TestOutcome.Passed,
    Message: exe ?? $"未在默认目录找到：{QyCamPaths.DefaultInstallDirectory}"));

report.Add(new TestStepResult(
    StepNumber: 2,
    Name: "运行时版本检查",
    Outcome: Environment.Version.Major >= 8 ? TestOutcome.Passed : TestOutcome.Failed,
    Message: $".NET {Environment.Version}"));

Console.WriteLine($"== {report.SuiteName} ==");
Console.WriteLine($"主机：{Environment.MachineName}  系统：{Environment.OSVersion}");
Console.WriteLine();

foreach (var step in report.Steps)
{
    var tag = step.Outcome switch
    {
        TestOutcome.Passed => "PASS",
        TestOutcome.Failed => "FAIL",
        TestOutcome.Skipped => "SKIP",
        _ => "WARN",
    };
    Console.WriteLine($"[{tag}] STEP{step.StepNumber} {step.Name}  {step.Message}");
}

Console.WriteLine();
Console.WriteLine($"汇总：{report.ToSummaryLine()}");

return report.IsSuccess ? 0 : 1;
