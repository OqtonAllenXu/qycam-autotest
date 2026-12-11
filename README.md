# QY CAM 自动化测试工具

为 QY CAM V2.5 编写的自动化回归测试工具，逐步替代人工点击验证。

后续计划封装为 MCP Server，让 AI 能直接调用测试能力。

## 快速开始

```powershell
# 完整构建：还原 -> 编译 -> 跑测试 -> 打包
.\build.ps1
```

成功时输出：

```
构建成功！用时 x 秒
 安装包：...\artifacts\package\QyCamAutoTest-0.1.0-时间戳.zip
```

## 环境要求

- .NET 8 SDK
- Visual Studio 2022 社区版（可选，用于调试）
- QY CAM V2.5（自动化测试的目标程序）

## 项目结构

```
src/QyCamAutoTest.Core    核心逻辑，可被单元测试覆盖
src/QyCamAutoTest.Cli     程序入口，最终打包为 exe
tests/QyCamAutoTest.Core.Tests   单元测试，提交前必须全绿
artifacts/                编译产物与安装包，不纳入版本管理
```

## 开发流程

1. 提需求（目标 / 输入 / 成功标准 / 约束）
2. AI 编写代码
3. `.\build.ps1` 验证，测试必须全绿
4. 提交并推送

详见 [开发环境说明.md](开发环境说明.md)。
