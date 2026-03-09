# PSH 机械式车位设计系统 (XzPsh)

[![Platform](https://img.shields.io/badge/Platform-ZWCAD%202020-blue.svg)](https://www.zwsoft.com/)
[![Framework](https://img.shields.io/badge/.NET%20Framework-4.5-brightgreen.svg)](https://dotnet.microsoft.com/)
[![Language](https://img.shields.io/badge/Language-C%23-blue.svg)](https://learn.microsoft.com/dotnet/csharp/)

XzPsh 是一套面向 PSH（升降横移类机械式停车设备）的设计系统。系统围绕车位设计规则、几何拓扑关系与工程绘图流程，将机械车位方案中的区域识别、设备排布、干涉检测、区位整理和统计出图整合为统一的设计过程，以提升方案阶段的设计效率与图纸一致性。

## 项目简介

在机械车位方案设计中，设计人员通常需要反复处理场地识别、设备布置、干涉判断、区位整理以及统计表输出等任务。XzPsh 将这些高频且相互关联的工作组织为一套连续的设计流程，使室内与室外 PSH 方案能够在同一套工程环境中完成生成、调整与输出。

系统的重点不只是自动绘制图元，而是将设计规则、拓扑关系处理和工程输出过程沉淀到代码中，使设计结果更稳定，方案迭代更高效。

## 核心能力

- 规则驱动的设计组织能力  
  将车位布置逻辑、设备组合关系和方案约束统一到同一套设计规则中。

- 面向图形对象的拓扑处理能力  
  围绕区域、边界、柱网、设备与连接关系建立稳定的图形处理逻辑。

- 面向方案迭代的工程调整能力  
  支持在同一套图纸环境中持续完成生成、修正、替换、整理和复核。

- 面向交付结果的工程输出能力  
  将设计过程自然衔接到统计、编号整理和 BOM 输出等交付环节。

## 主要命令

项目加载到 ZWCAD 后，可通过以下命令进入主要功能：

| 命令 | 说明 |
| :--- | :--- |
| `GenerateParkRegion` | 启动室内车位布置流程 |
| `OutdoorPSH` | 启动室外车位布置流程 |
| `StatisticalParking` | 统计车位并输出结果表 |
| `CheckDistance` | 执行干涉检测 |
| `ReplaceEquip` | 批量替换设备模型 |
| `SortAndInsertPower` | 排序并插入电源点 |
| `ClearParkRegion` | 清理停车区域图元 |

## 系统运行要求

- **操作系统**：Windows 10 / 11
- **系统组件**：.NET Framework 4.5 及以上版本
- **图形环境**：ZWCAD 2020

## 部署与加载

1. 启动 ZWCAD 2020。
2. 调出命令行或扩展加载工具。
3. 载入系统核心模块 `XzPsh.dll` 完成系统加载。

## 代码结构

代码按职责整理为以下几个部分：

```text
XZPSH/
├── README.md
├── .gitignore
├── XzPsh.sln
└── XzPsh/
    ├── XzPsh.csproj
    ├── app.config
    ├── packages.config
    ├── Application/        # 命令入口、系统初始化
    ├── Cad/                # CAD 交互、图层、实体、菜单、Jig
    ├── Core/               # 核心数据结构、设备参数、全局配置
    ├── Geometry/           # 几何算法、裁剪与边界处理
    ├── Services/           # 统计、Excel、CSV 等辅助功能
    ├── UI/Forms/           # 界面流程与表单资源
    └── Properties/
```

几个关键文件：

- `Application/Commands.cs`  
  定义主要命令入口，是项目流程的总入口。

- `Application/PlugInApp.cs`  
  负责系统初始化和运行时挂载逻辑。

- `Core/Setting.cs`  
  集中管理运行路径、资源目录和服务地址等全局配置。

- `Geometry/AreaOp.cs` 与 `Geometry/GeomAlgo.cs`  
  承担车位区域处理与几何关系计算相关逻辑。

- `Services/Statistics.cs`  
  负责车位统计、表格绘制与 Excel 导出。

## 技术栈

- C#
- .NET Framework 4.5
- WinForms
- ZWCAD 2020 API
- Microsoft Office Interop Excel
- Newtonsoft.Json

## 说明

- 仓库不包含 `.dwg` 模型资源文件，这些文件已通过 `.gitignore` 排除。
- 项目依赖 ZWCAD 本地安装目录中的相关 DLL。
- Excel 导出依赖本机 Office 组件。
