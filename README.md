<div align="center">

# War3StringHash

**Warcraft III StringHash（SStrHash2）的 .NET 8 工具库与命令行程序**

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)

</div>

---

## 目录

- [特性](#特性)
- [快速开始](#快速开始)
  - [命令行](#命令行)
  - [作为库使用](#作为库使用)
- [API](#api)
- [算法要点](#算法要点)
- [参考测试向量](#参考测试向量)
- [项目结构](#项目结构)
- [备注](#备注)
- [参考链接](#参考链接)

## 特性

| 特性 | 说明 |
| :--- | :--- |
| 输入规范化 | `/` 与 `\` 等价，输入统一转换为大写 |
| 编码 | UTF-8 |
| 哈希算法 | Bob Jenkins lookup2 / SStrHash2，32 位有符号整数 |
| 目标框架 | .NET 8.0 |
| 公共 API | `War3StringHash.StringHash(string)` |

## 快速开始

环境要求：.NET SDK 8.0 或更高版本。

### 命令行

```bash
# 单个输入
dotnet run --project StringHash.csproj -- cx
# 22180875

# 多个输入：每个参数输出一行哈希
dotnet run --project StringHash.csproj -- cx "units\path.mdx"
```

无参数时打印用法并以退出码 `1` 结束；`--help` 以 `0` 结束。

### 作为库使用

```csharp
using StringHash;

int hash = War3StringHash.StringHash(@"units\path.mdx");
```

## API

```csharp
public static int War3StringHash.StringHash(string inputs)
```

- **返回值**：与 JASS `StringHash` 一致的 32 位有符号整数。
- **异常**：`inputs` 为 `null` 时抛出 `ArgumentNullException`。

## 算法要点

1. 输入规范化：`/` 替换为 `\`，并执行 `ToUpperInvariant()`。
2. 使用 UTF-8 编码为字节序列。
3. 初始化：`a = b = 0x9E3779B9`，`c = 0`。
4. 每 12 字节读入 3 个 little-endian `uint`，执行 lookup2 的 `Mix` 步骤。
5. 不足 12 字节的尾部按 lookup2 的 switch fall-through 规则累加，长度计入 `c`。
6. 再次 `Mix` 后返回 `c`（32 位有符号整数）。

> 全部运算为模 2^32 运算，代码中使用 `unchecked` 与 `uint` 明确表达。

## 参考测试向量

| 输入 | StringHash |
| :--- | ---: |
| `""` | -1119235827 |
| `cx` | 22180875 |
| `helloworld` | 1839003400 |
| `verylongteststring1234567890` | 1092661835 |
| `debug` | -1510899478 |
| `ac3w2w7` | 836025351 |
| `aa` | -244676034 |
| `a/b` | -2092314359 |
| `中文` | 493334633 |
| `😀` | 392665818 |
| `straße` | 146677860 |

- `StringHash("a/b") == StringHash("a\b")`
- `StringHash("CX") == StringHash("cx")`

## 项目结构

```text
War3StringHash/
├─ War3StringHash.cs          # 哈希核心实现
├─ Program.cs                 # 命令行入口
├─ StringHash.csproj          # SDK-style 项目文件
├─ StringHash.sln
├─ Properties/
│  └─ AssemblyInfo.cs
├─ .editorconfig
├─ .gitignore
└─ .github/workflows/ci.yml   # CI：仅构建
```

## 备注

- 当前对输入使用 `ToUpperInvariant()` 做 Unicode 大写处理；经典 SStrHash2 参考实现只对 ASCII `a-z` 转大写。如需逐字节复刻旧版行为，可改为仅 ASCII 大写。
- `bin/`、`obj/` 为构建输出，已由 `.gitignore` 忽略。

## 参考链接

- [jassdoc · StringHash](http://lep.nrw/jassbot/doc/StringHash)
- [JStringHash · 测试向量](https://github.com/zach-cloud/JStringHash/blob/master/src/test/resources/stringHash/StringHash.feature)
- [Bob Jenkins · Hash Functions](http://burtleburtle.net/bob/hash/doobs.html)
