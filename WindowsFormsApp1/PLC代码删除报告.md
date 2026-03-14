# PLC采集代码删除报告

**生成时间**: 2026-01-09  
**目标**: 移除所有PLC采集相关代码，仅保留二维码数据保存功能

---

## 一、需要完全删除的文件（3个）

| 文件路径 | 说明 | 代码行数 |
|----------|------|----------|
| `PLCDataViewer.cs` | PLC数据查看器窗体 | 331行 |
| `SerialConnectcs.cs` | PLC Modbus RTU连接类 | 79行 |
| `PLC数据记录说明.md` | PLC功能说明文档 | - |

**删除操作**:
```
删除文件: PLCDataViewer.cs
删除文件: SerialConnectcs.cs
删除文件: PLC数据记录说明.md
```

---

## 二、Form1.cs 需要删除的代码

### 2.1 字段/变量声明（Line 19-50区域）

```csharp
// 删除以下变量声明
SerialConnectcs Rtu = new SerialConnectcs();                    // Line 19
private float latestPlcValue = 0.0f;                            // Line 23
private bool hasNewPlcData = false;                             // Line 25
private DateTime lastPlcUiUpdate = DateTime.MinValue;           // Line 28
private const int PlcUiUpdateIntervalMs = 100;                  // Line 29
private readonly List<byte> _plcBuffer = new List<byte>();      // Line 32
private bool autoConnectPlcPort = false;                        // Line 39
private static string pLCcomboBoxPort = "";                     // Line 46
private static string pLCcomboBoxParity = "None";               // Line 47
private static string pLCcomboBoxStopBits = "1";                // Line 48
private static string pLCcomboBoxDataBits = "8";                // Line 49
private static string pLCcomboBoxBaudRate = "19200";            // Line 50
SerialPort serialClass2 = new SerialPort();                     // Line 306
```

### 2.2 需要删除的完整方法

| 方法名 | 行号范围 | 功能说明 |
|--------|----------|----------|
| `PLCopenserial_Button_Click` | 307-344 | PLC串口连接按钮事件 |
| `SerialClass2_ModbusDataReceived` | 429-453 | PLC串口数据接收事件 |
| `ProcessPlcBuffer` | 456-520 | 处理PLC数据缓冲区 |
| `ProcessModbusFrame` | 523-593 | 解析Modbus数据帧 |
| `CalculateModbusCRC` | 596-616 | 计算Modbus CRC校验 |
| `AttemptConnectPlcPort` | 1078-1126 | PLC串口自动重连 |
| `IsValueWithinLimitsAndShowAlarm` | 827-849 | PLC数值上下限检查 |
| `ModbusHelper` 静态类 | 973-982 | Modbus数据转换辅助类 |
| 废弃PLC代码块(注释) | 365-426 | 旧版PLC数据接收 |
| 废弃PLC代码块(注释) | 618-677 | 旧版NModbus4代码 |

### 2.3 需要删除的事件处理方法（Line 965-969）

```csharp
// 删除以下5个PLC ComboBox事件
private void PLCcomboBoxPort_SelectedIndexChanged(object sender, EventArgs e)
private void PLCcomboBoxBaudRate_SelectedIndexChanged(object sender, EventArgs e)
private void PLCcomboBoxParity_SelectedIndexChanged(object sender, EventArgs e)
private void PLCcomboBoxDataBits_SelectedIndexChanged(object sender, EventArgs e)
private void PLCcomboBoxStopBits_SelectedIndexChanged(object sender, EventArgs e)
```

### 2.4 需要修改的方法

#### 2.4.1 构造函数 Form1() - 删除 Line 68-73
```csharp
// 删除以下PLC串口属性填充代码
SerialPortComboBoxFill PLCserialPortComboBoxFill = new SerialPortComboBoxFill();
PLCserialPortComboBoxFill.FillParityComboBox(PLCcomboBoxParity);
PLCserialPortComboBoxFill.FillStopBitsComboBox(PLCcomboBoxStopBits);
PLCserialPortComboBoxFill.FillDataBitsComboBox(PLCcomboBoxDataBits);
PLCserialPortComboBoxFill.FillBaudRateComboBox(PLCcomboBoxBaudRate);
```

#### 2.4.2 构造函数 Form1() - 删除 Line 77-79
```csharp
// 删除上下限配置加载
UpperLimitTextBox.Text = Properties.Settings.Default.UpperLimit.ToString();
LowerLimitTextBox.Text = Properties.Settings.Default.LowerLimit.ToString();
```

#### 2.4.3 LoadComboBoxSelections() - 删除 Line 242-246
```csharp
// 删除以下代码
PLCcomboBoxPort.SelectedItem = pLCcomboBoxPort;
PLCcomboBoxParity.SelectedItem = pLCcomboBoxParity;
PLCcomboBoxStopBits.SelectedItem = pLCcomboBoxStopBits;
PLCcomboBoxDataBits.SelectedItem = pLCcomboBoxDataBits;
PLCcomboBoxBaudRate.SelectedItem = pLCcomboBoxBaudRate;
```

#### 2.4.4 comboBox_SelectedIndexChanged() - 删除 Line 256-260
```csharp
// 删除以下代码
if (PLCcomboBoxPort.SelectedItem != null) pLCcomboBoxPort = PLCcomboBoxPort.SelectedItem.ToString();
if (PLCcomboBoxParity.SelectedItem != null) pLCcomboBoxParity = PLCcomboBoxParity.SelectedItem.ToString();
if (PLCcomboBoxStopBits.SelectedItem != null) pLCcomboBoxStopBits = PLCcomboBoxStopBits.SelectedItem.ToString();
if (PLCcomboBoxDataBits.SelectedItem != null) pLCcomboBoxDataBits = PLCcomboBoxDataBits.SelectedItem.ToString();
if (PLCcomboBoxBaudRate.SelectedItem != null) pLCcomboBoxBaudRate = PLCcomboBoxBaudRate.SelectedItem.ToString();
```

#### 2.4.5 RefreshComPorts() - 删除 Line 175, 185-186, 194-197
```csharp
// 删除以下代码
string selectedPlcPort = PLCcomboBoxPort.SelectedItem as string;
PLCcomboBoxPort.Items.Clear();
PLCcomboBoxPort.Items.AddRange(ports);
if (!string.IsNullOrEmpty(selectedPlcPort) && PLCcomboBoxPort.Items.Contains(selectedPlcPort))
{
    PLCcomboBoxPort.SelectedItem = selectedPlcPort;
}
```

#### 2.4.6 ProcessAndSaveData() - 需要重写（Line 703-825）

**删除的逻辑**:
- Line 728-733: PLC数据检查 (`hasNewPlcData`)
- Line 736-740: PLC数值上下限检查 (`IsValueWithinLimitsAndShowAlarm`)
- Line 787: 测试结果基于PLC值的判断
- Line 797: `productClearance` 保存PLC值
- Line 804-815: 保存后清空PLC缓冲区

**简化后的逻辑**: 扫描二维码 → 检查重复 → 直接保存

#### 2.4.7 Form1_FormClosing() - 删除 Line 867-874
```csharp
// 删除以下代码
serialClass2.DataReceived -= SerialClass2_ModbusDataReceived;
if (serialClass2.IsOpen)
{
    serialClass2.Close();
}
```

#### 2.4.8 SaveSettingsButton_Click() - 删除 Line 880-888, 908部分
```csharp
// 删除上下限验证和保存逻辑
```

#### 2.4.9 LoadSettings() - 删除 Line 945-946
```csharp
// 删除以下代码
UpperLimitTextBox.Text = Properties.Settings.Default.UpperLimit.ToString();
LowerLimitTextBox.Text = Properties.Settings.Default.LowerLimit.ToString();
```

#### 2.4.10 PortCheckTimer_Tick() - 删除 Line 1016-1019
```csharp
// 删除以下代码
if (autoConnectPlcPort && !serialClass2.IsOpen)
{
    AttemptConnectPlcPort();
}
```

---

## 三、Form1.Designer.cs 需要删除的UI控件

### 3.1 控件声明（删除）

```csharp
private System.Windows.Forms.TextBox PLCDATAtextbox;
private System.Windows.Forms.Button PLCopenserial_Button;
private System.Windows.Forms.ComboBox PLCcomboBoxPort;
private System.Windows.Forms.ComboBox PLCcomboBoxBaudRate;
private System.Windows.Forms.ComboBox PLCcomboBoxParity;
private System.Windows.Forms.ComboBox PLCcomboBoxDataBits;
private System.Windows.Forms.ComboBox PLCcomboBoxStopBits;
private System.Windows.Forms.Label label2;  // "PLC测试数据"标签
private System.Windows.Forms.TextBox UpperLimitTextBox;
private System.Windows.Forms.TextBox LowerLimitTextBox;
private System.Windows.Forms.Label label12; // 上限标签
private System.Windows.Forms.Label label13; // 下限标签（如果存在）
```

### 3.2 InitializeComponent() 中删除

删除上述控件的所有：
- `new` 语句
- 属性设置（Location, Size, Text, Font等）
- 事件绑定（Click, SelectedIndexChanged等）
- `Controls.Add()` 语句

---

## 四、数据库修改 (DataManager.cs)

### 4.1 删除 ProductClearance 字段

**修改 InitializeDatabase() 方法**:

```csharp
// 修改前的表结构
CREATE TABLE ProductData (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    QRCode TEXT NOT NULL,
    ProductName TEXT,
    ProductClearance TEXT,  // 删除此字段
    TestResult TEXT,
    TestDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    Remarks TEXT
);

// 修改后的表结构
CREATE TABLE ProductData (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    QRCode TEXT NOT NULL,
    ProductName TEXT,
    TestDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    Remarks TEXT
);
```

### 4.2 修改相关方法

| 方法 | 修改内容 |
|------|----------|
| `InsertData()` | 移除 `productClearance` 参数 |
| `UpdateData()` | 移除 `productClearance` 参数 |
| 所有 SELECT 查询 | 不再包含 ProductClearance 字段 |

### 4.3 数据迁移（如果需要保留历史数据）

```sql
-- 创建新表
CREATE TABLE ProductData_new (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    QRCode TEXT NOT NULL,
    ProductName TEXT,
    TestDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    Remarks TEXT
);

-- 迁移数据（不包含ProductClearance和TestResult）
INSERT INTO ProductData_new (Id, QRCode, ProductName, TestDate, Remarks)
SELECT Id, QRCode, ProductName, TestDate, Remarks FROM ProductData;

-- 删除旧表
DROP TABLE ProductData;

-- 重命名新表
ALTER TABLE ProductData_new RENAME TO ProductData;
```

---

## 五、Properties.Settings 配置删除

删除 `Settings.settings` 文件中的以下配置项：
- `UpperLimit` (float)
- `LowerLimit` (float)

---

## 六、可能需要删除的引用

检查并删除以下NuGet包（如果不再使用）：
- `NModbus4` - Modbus通信库

**删除文件**:
- `bin/Debug/NModbus4.dll`
- `bin/Debug/NModbus4.xml`
- `packages/NModbus4.*` 文件夹

---

## 七、删除统计

| 类别 | 删除内容 | 预估行数 |
|------|----------|----------|
| 完整文件 | 3个文件 | ~410行 |
| Form1.cs 方法 | 10+个方法 | ~400行 |
| Form1.cs 变量 | 15+个变量 | ~20行 |
| Form1.Designer.cs | UI控件 | ~150行 |
| DataManager.cs | 字段和逻辑 | ~30行 |
| **总计** | - | **~1010行** |

---

## 八、删除后的程序功能

删除PLC代码后，程序将简化为：

1. **二维码扫描枪串口连接** - 保留
2. **扫描二维码** - 保留
3. **检查二维码重复**（7天内）- 保留
4. **检查二维码位数** - 保留
5. **保存到SQLite数据库** - 保留（简化字段）
6. **数据管理页面** - 保留

**删除的功能**:
- ❌ PLC串口连接
- ❌ PLC数据采集（Modbus RTU从站）
- ❌ PLC数值显示
- ❌ 上下限报警检查
- ❌ 产品游隙数据保存
- ❌ PLC数据查看器

---

## 九、操作建议

1. **备份项目** - 在删除前完整备份整个项目
2. **按顺序删除** - 先删除独立文件，再修改Form1
3. **编译测试** - 每删除一部分后编译，确保无错误
4. **数据库迁移** - 如需保留历史数据，先执行迁移脚本
5. **重新发布** - 删除完成后重新编译发布

---

*报告结束*
