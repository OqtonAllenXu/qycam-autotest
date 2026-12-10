namespace QyCamAutoTest.Core;

/// <summary>定位 QY CAM 的安装目录和相关文件，供自动化流程使用。</summary>
public static class QyCamPaths
{
    public const string DefaultInstallDirectory = @"C:\Program Files\UDS\QY CAM V2.5";

    /// <summary>返回 QYCAM.exe 的完整路径；未找到时返回 null。</summary>
    public static string? FindExecutable(string? installDirectory = null)
    {
        var dir = string.IsNullOrWhiteSpace(installDirectory) ? DefaultInstallDirectory : installDirectory;
        var exe = Path.Combine(dir, "QYCAM.exe");
        return File.Exists(exe) ? exe : null;
    }

    /// <summary>license 必须放在 QYCAM.exe 同级的 license 目录下。</summary>
    public static string GetLicensePath(string installDirectory) =>
        Path.Combine(installDirectory, "license", "QYLic.lic");
}
