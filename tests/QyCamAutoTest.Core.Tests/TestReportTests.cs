using QyCamAutoTest.Core;

namespace QyCamAutoTest.Core.Tests;

public class TestReportTests
{
    [Fact]
    public void 全部步骤通过时_报告判定为成功()
    {
        var report = new TestReport("单元测试");
        report.Add(new TestStepResult(1, "第一步", TestOutcome.Passed));
        report.Add(new TestStepResult(2, "第二步", TestOutcome.Passed));

        Assert.True(report.IsSuccess);
        Assert.Equal(2, report.PassedCount);
        Assert.Equal(0, report.FailedCount);
    }

    [Fact]
    public void 存在失败步骤时_报告判定为失败()
    {
        var report = new TestReport("单元测试");
        report.Add(new TestStepResult(1, "第一步", TestOutcome.Passed));
        report.Add(new TestStepResult(2, "第二步", TestOutcome.Failed, "按钮没有出现"));

        Assert.False(report.IsSuccess);
        Assert.Equal(1, report.FailedCount);
    }

    [Fact]
    public void 警告不导致失败()
    {
        var report = new TestReport("单元测试");
        report.Add(new TestStepResult(1, "IPW 显示", TestOutcome.Warning, "开关不存在"));

        Assert.True(report.IsSuccess);
        Assert.Equal(1, report.WarningCount);
    }

    [Fact]
    public void 汇总行包含各类计数()
    {
        var report = new TestReport("单元测试");
        report.Add(new TestStepResult(1, "a", TestOutcome.Passed));
        report.Add(new TestStepResult(2, "b", TestOutcome.Failed));
        report.Add(new TestStepResult(3, "c", TestOutcome.Warning));
        report.Add(new TestStepResult(4, "d", TestOutcome.Skipped));

        Assert.Equal("通过 1 / 失败 1 / 警告 1 / 跳过 1", report.ToSummaryLine());
    }

    [Fact]
    public void 总耗时为各步骤耗时之和()
    {
        var report = new TestReport("单元测试");
        report.Add(new TestStepResult(1, "a", TestOutcome.Passed, Duration: TimeSpan.FromSeconds(2)));
        report.Add(new TestStepResult(2, "b", TestOutcome.Passed, Duration: TimeSpan.FromSeconds(3)));

        Assert.Equal(TimeSpan.FromSeconds(5), report.TotalDuration);
    }
}

public class QyCamPathsTests
{
    [Fact]
    public void 指定的目录不存在exe时_返回null()
    {
        var result = QyCamPaths.FindExecutable(@"C:\这个目录肯定不存在\QY CAM");

        Assert.Null(result);
    }

    [Fact]
    public void license路径固定在exe同级license目录()
    {
        var path = QyCamPaths.GetLicensePath(@"D:\Package\Release");

        Assert.Equal(@"D:\Package\Release\license\QYLic.lic", path);
    }
}
