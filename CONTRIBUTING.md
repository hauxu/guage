# 参与开发

更矩是 Windows 上的用时统计工具，代码以 MIT 许可发布。改之前请先读这份，以及根目录的 `README.md` 和 `.editorconfig`。

## 环境

- Windows 10 及以上
- Visual Studio 2022，勾选「.NET 桌面开发」工作负载与 .NET Framework 4.8 目标包
- NuGet 包随解决方案还原，不需要额外装 SDK

## 构建

命令行：

```powershell
msbuild guage.sln /t:Restore
msbuild guage.sln /p:Configuration=Release /p:Platform=x64
```

也可以直接用 Visual Studio 打开 `guage.sln`，选 `Release | x64` 生成。日常调试用 `Debug | x64`。

## 测试

测试工程不使用 xUnit/NUnit/MSTest 等测试框架，断言为自写极简实现（被测代码链路仍会传递引用 BouncyCastle、EntityFramework 等 NuGet 程序包）：

```powershell
msbuild Tests\Guage.Tests\Guage.Tests.csproj /p:Configuration=Release /p:Platform=x64
.\Tests\Guage.Tests\bin\x64\Release\Guage.Tests.exe
```

全部通过时退出码为 0，末尾会打印「通过 N，失败 0」。加功能就加一组，别只改代码不补测试。

## 提交前

1. 新增代码能编译，且没有引入新的编译警告
2. 测试全绿
3. 不提交 `bin/`、`obj/`、`packages/`、任何 keystore 与私钥
4. 新增 `.cs` 文件按 `.editorconfig` 存成 UTF-8 带 BOM（VS 里「另存为 → 使用编码保存」勾选 Unicode (UTF-8 with signature)）

## 代码约定

- 缩进 4 空格，行尾 CRLF，文件末尾留一个换行
- 注释写中文，说结论和原因，不写「注意」「统一入口」这类空话
- 注释里不要出现本机绝对路径、账号、内网地址、令牌
- 界面文案能删就删，别写「点击即可…」

## 分支与 PR

- 从 `master` 切分支，一个 PR 只做一件事
- 说明动机、改了什么、怎么验证的；界面改动附截图
- 涉及存储格式、更新链路、签名校验的改动，请在 PR 里单独说明兼容性

## 安全

- 漏洞不要开公开 issue，按 [安全策略](.github/SECURITY.md) 私下报告
- 发布签名的私钥只存在于发布机，绝不入库；客户端信任的公钥以 `Updater/UpdateSignatureVerifier.cs` 的 `PublicKeyV1` 为准，`tools/keys/` 下的 `.pub` 只是生成时的留档，不作为信任源
- 浏览器扩展与本机之间只走 `127.0.0.1`，不要新增对外监听

## 许可

提交即表示同意以 MIT 许可发布你的改动。
