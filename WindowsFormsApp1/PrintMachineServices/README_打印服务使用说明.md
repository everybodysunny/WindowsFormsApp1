# 打印服务使用说明

## 功能概述

本打印服务提供以下功能：
1. **自动搜索打印机** - 自动检测系统中所有可用的打印机
2. **标签打印** - 打印包含二维码、产品信息和游隙数据的标签
3. **报告打印** - 打印完整的产品质量检测报告
4. **打印预览** - 在打印前预览打印内容

## 安装依赖

项目需要以下 NuGet 包：
- **ZXing.Net** (v0.16.9) - 用于生成二维码

### 安装方法：

在 Visual Studio 中打开 **程序包管理器控制台**，运行：

```powershell
Install-Package ZXing.Net -Version 0.16.9
```

或者在项目上右键 → 管理 NuGet 程序包 → 搜索 "ZXing.Net" → 安装

## 使用方法

### 1. 在 Form1.cs 中使用打印服务

```csharp
using WindowsFormsApp1.PrintMachineServices;

// 创建打印服务实例
PrintService printService = new PrintService();

// 设置打印机（可选，不设置则使用默认打印机）
printService.SetPrinter("打印机名称");

// 设置打印数据
printService.SetPrintData(
    qrCode: "产品二维码数据",
    product: "产品名称",
    plcValue: 0.123,  // 游隙值（已除以1000的真实值）
    time: DateTime.Now,
    remark: "备注信息"
);

// 打印标签
bool success = printService.PrintLabel();

// 或打印报告
bool success = printService.PrintReport();

// 打印预览
printService.ShowPrintPreview(isLabel: true);  // true=标签预览, false=报告预览
```

### 2. 在数据保存成功后自动打印

修改 `Form1.cs` 中的数据保存逻辑，在保存成功后自动打印。

## 打印内容说明

### 标签打印内容：
- 标题："产品质量检测标签"
- 二维码图片（150x150像素）
- 产品名称
- 二维码数据
- 游隙值（精确到3位小数）
- 检测时间
- 备注信息
- 打印时间

### 报告打印内容：
- 标题："产品质量检测报告"
- 一、基本信息
- 二、检测数据
- 三、备注信息
- 产品二维码（200x200像素）
- 签名区
- 报告生成时间

## 注意事项

1. **ZXing.Net 依赖**：必须安装 ZXing.Net NuGet 包
2. **打印机驱动**：确保系统已安装打印机驱动
3. **数据精度**：游隙值显示精确到3位小数

